using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Categories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Categories;
using Xunit;

namespace Api.Tests.Integration.Categories;

public class CategoriesControllerTests(IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory), IAsyncLifetime
{
     private const string BaseRoute = "categories";

    private readonly Category _existingCategory = CategoriesTestData.FirstTestCategory();

    [Fact]
    public async Task ShouldCreateCategory()
    {
        // Arrange
        var request = new CreateCategoryDto("Вечеря");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<CategoryDto>();
        responseDto.Should().NotBeNull();

        var categoryId = new CategoryId(responseDto!.Id);
        var dbCategory = await Context.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == categoryId);

        dbCategory.Should().NotBeNull();
        dbCategory!.Name.Should().Be("Вечеря");
    }

    [Fact]
    public async Task ShouldNotCreateCategoryBecauseNameAlreadyExists()
    {
        // Arrange
        var request = new CreateCategoryDto(_existingCategory.Name);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var count = await Context.Categories.AsNoTracking().CountAsync(x => x.Name == _existingCategory.Name);
        count.Should().Be(1);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ShouldNotCreateCategoryBecauseNameIsInvalid(string name)
    {
        // Arrange
        var request = new CreateCategoryDto(name);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldGetCategoryById()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{_existingCategory.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<CategoryDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_existingCategory.Id.Value);
        responseDto.Name.Should().Be(_existingCategory.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFoundForUnknownCategory()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Categories.AddAsync(_existingCategory);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Categories.RemoveRange(Context.Categories);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}