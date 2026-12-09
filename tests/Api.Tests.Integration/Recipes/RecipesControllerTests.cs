using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Application.Common.Interfaces.Services;
using Domain.Categories;
using Domain.Recipes;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common;
using Tests.Common.TestDoubles;
using Tests.Data.Categories;
using Tests.Data.Recipes;
using Xunit;

namespace Api.Tests.Integration.Recipes;

public class RecipesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "recipes";

    private readonly Category _firstCategory;
    private readonly Category _secondCategory;
    private readonly Recipe _existingRecipe;
    private readonly RecipePhoto _existingPhoto;
    private readonly InMemoryFileStorage _fileStorage;

    public RecipesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstCategory = CategoriesTestData.FirstTestCategory();
        _secondCategory = CategoriesTestData.SecondTestCategory();
        _existingRecipe = RecipesTestData.FirstTestRecipe(_firstCategory.Id);
        _existingPhoto = RecipesTestData.TestPhoto(_existingRecipe.Id);
        _fileStorage = (InMemoryFileStorage)factory.Services.GetRequiredService<IFileStorage>();
    }

    [Fact]
    public async Task ShouldGetAllRecipesWithCategories()
    {
        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var recipes = await response.Content.ReadFromJsonAsync<List<RecipeDto>>();
        recipes.Should().NotBeNull();

        var recipe = recipes!.Single(r => r.Id == _existingRecipe.Id.Value);
        recipe.Categories.Should().ContainSingle(c => c.Id == _firstCategory.Id.Value);
    }

    [Fact]
    public async Task ShouldCreateRecipe()
    {
        // Arrange
        var request = new CreateRecipeDto(
            "Сирники",
            "Ніжні сирники з домашнього сиру",
            [_firstCategory.Id.Value, _secondCategory.Id.Value],
            new RecipeDetailsDto(20, 2, 350));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<RecipeDto>();
        responseDto.Should().NotBeNull();

        var recipeId = new RecipeId(responseDto!.Id);
        var dbRecipe = await Context.Recipes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == recipeId);

        dbRecipe.Should().NotBeNull();
        dbRecipe!.Title.Should().Be("Сирники");
        dbRecipe.Details.CookingTimeMinutes.Should().Be(20);
        dbRecipe.Details.Servings.Should().Be(2);
        dbRecipe.Details.Calories.Should().Be(350);

        var dbCategoryIds = await Context.RecipeCategories.AsNoTracking()
            .Where(x => x.RecipeId == recipeId)
            .Select(x => x.CategoryId)
            .ToListAsync();

        dbCategoryIds.Select(x => x.Value)
            .Should().BeEquivalentTo(new[] { _firstCategory.Id.Value, _secondCategory.Id.Value });

        EmailSendingService.SentNotifications.Should().Contain("Сирники");
    }

    [Fact]
    public async Task ShouldNotCreateRecipeBecauseCategoryNotFound()
    {
        // Arrange
        var unknownCategoryId = Guid.NewGuid();
        var request = new CreateRecipeDto(
            "Сирники",
            "Ніжні сирники з домашнього сиру",
            [unknownCategoryId],
            null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(unknownCategoryId.ToString());

        var exists = await Context.Recipes.AsNoTracking().AnyAsync(x => x.Title == "Сирники");
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotCreateRecipeBecauseTitleAlreadyExists()
    {
        // Arrange
        var request = new CreateRecipeDto(
            _existingRecipe.Title,
            "Інший опис борщу",
            [_firstCategory.Id.Value],
            null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData("Ab", "Ніжні сирники з домашнього сиру", true)]
    [InlineData("Сирники", "", true)]
    [InlineData("Сирники", "Ніжні сирники з домашнього сиру", false)]
    public async Task ShouldNotCreateRecipeBecauseRequestIsInvalid(string title, string description, bool withCategories)
    {
        // Arrange
        var categoryIds = withCategories ? new List<Guid> { _firstCategory.Id.Value } : new List<Guid>();
        var request = new CreateRecipeDto(title, description, categoryIds, null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateRecipe()
    {
        // Arrange
        var request = new UpdateRecipeDto(
            _existingRecipe.Id.Value,
            "Борщ український",
            "Червоний борщ на яловичому бульйоні",
            [_secondCategory.Id.Value],
            new RecipeDetailsDto(120, 8, 280));

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var dbRecipe = await Context.Recipes.AsNoTracking().FirstAsync(x => x.Id == _existingRecipe.Id);

        dbRecipe.Title.Should().Be("Борщ український");
        dbRecipe.Description.Should().Be("Червоний борщ на яловичому бульйоні");
        dbRecipe.UpdatedAt.Should().NotBeNull();
        dbRecipe.Details.Servings.Should().Be(8);

        var dbCategoryIds = await Context.RecipeCategories.AsNoTracking()
            .Where(x => x.RecipeId == _existingRecipe.Id)
            .Select(x => x.CategoryId)
            .ToListAsync();

        dbCategoryIds.Select(x => x.Value)
            .Should().BeEquivalentTo(new[] { _secondCategory.Id.Value });
    }

    [Fact]
    public async Task ShouldNotUpdateRecipeBecauseCategoryNotFound()
    {
        // Arrange
        var request = new UpdateRecipeDto(
            _existingRecipe.Id.Value,
            "Борщ український",
            "Червоний борщ на яловичому бульйоні",
            [Guid.NewGuid()],
            null);

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbRecipe = await Context.Recipes.AsNoTracking().FirstAsync(x => x.Id == _existingRecipe.Id);
        dbRecipe.Title.Should().Be(_existingRecipe.Title);
    }

    [Fact]
    public async Task ShouldNotUpdateUnknownRecipe()
    {
        // Arrange
        var request = new UpdateRecipeDto(
            Guid.NewGuid(),
            "Борщ український",
            "Червоний борщ на яловичому бульйоні",
            [_firstCategory.Id.Value],
            null);

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteRecipe()
    {
        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{_existingRecipe.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var recipeExists = await Context.Recipes.AsNoTracking().AnyAsync(x => x.Id == _existingRecipe.Id);
        var linksExist = await Context.RecipeCategories.AsNoTracking().AnyAsync(x => x.RecipeId == _existingRecipe.Id);
        var photosExist = await Context.RecipePhotos.AsNoTracking().AnyAsync(x => x.RecipeId == _existingRecipe.Id);

        recipeExists.Should().BeFalse();
        linksExist.Should().BeFalse();
        photosExist.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotDeleteUnknownRecipe()
    {
        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldUploadPhoto()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([1, 2, 3]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        content.Add(fileContent, "file", "deruny.jpg");

        // Act
        var response = await Client.PostAsync($"{BaseRoute}/{_existingRecipe.Id}/images", content);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<RecipePhotoDto>();
        responseDto.Should().NotBeNull();

        var photoId = new RecipePhotoId(responseDto!.Id);
        var dbPhoto = await Context.RecipePhotos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == photoId);

        dbPhoto.Should().NotBeNull();
        dbPhoto!.RecipeId.Should().Be(_existingRecipe.Id);
        dbPhoto.OriginalName.Should().Be("deruny.jpg");

        _fileStorage.UploadedPaths.Should().Contain(responseDto.FilePath);
    }

    [Fact]
    public async Task ShouldNotUploadPhotoToUnknownRecipe()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([1, 2, 3]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        content.Add(fileContent, "file", "deruny.jpg");

        // Act
        var response = await Client.PostAsync($"{BaseRoute}/{Guid.NewGuid()}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Categories.AddRangeAsync(_firstCategory, _secondCategory);
        await Context.Recipes.AddAsync(_existingRecipe);
        await Context.RecipePhotos.AddAsync(_existingPhoto);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Recipes.RemoveRange(Context.Recipes);
        await Context.SaveChangesAsync();

        Context.Categories.RemoveRange(Context.Categories);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }
}