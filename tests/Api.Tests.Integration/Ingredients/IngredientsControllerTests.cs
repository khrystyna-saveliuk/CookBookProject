using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Categories;
using Domain.Ingredients;
using Domain.Recipes;
using FluentAssertions;
using LanguageExt.Pipes;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Categories;
using Tests.Data.Ingredients;
using Tests.Data.Recipes;
using Xunit;

namespace Api.Tests.Integration.Ingredients;

public class IngredientsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Ingredient _existingIngredient;
    private readonly Category _category;
    private readonly Recipe _recipe;

    public IngredientsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _existingIngredient = IngredientsTestData.FirstTestIngredient();
        _category = CategoriesTestData.FirstTestCategory();
        _recipe = RecipesTestData.FirstTestRecipe(_category.Id);
    }

    [Fact]
    public async Task ShouldCreateIngredient()
    {
        // Arrange
        var request = new CreateIngredientDto("Картопля");

        // Act
        var response = await Client.PostAsJsonAsync("ingredients", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<IngredientDto>();
        var ingredientId = new IngredientId(responseDto!.Id);
        var dbIngredient = await Context.Ingredients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == ingredientId);

        dbIngredient.Should().NotBeNull();
        dbIngredient!.Name.Should().Be("Картопля");
    }

    [Fact]
    public async Task ShouldNotCreateIngredientBecauseNameAlreadyExists()
    {
        // Arrange
        var request = new CreateIngredientDto(_existingIngredient.Name);

        // Act
        var response = await Client.PostAsJsonAsync("ingredients", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldAddIngredientToRecipe()
    {
        // Arrange
        var request = new AddRecipeIngredientDto(_existingIngredient.Id.Value, 300, MeasurementUnit.Gram);

        // Act
        var response = await Client.PostAsJsonAsync($"recipes/{_recipe.Id}/ingredients", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var dbRecipeIngredient = await Context.RecipeIngredients.AsNoTracking()
            .FirstOrDefaultAsync(x => x.RecipeId == _recipe.Id && x.IngredientId == _existingIngredient.Id);

        dbRecipeIngredient.Should().NotBeNull();
        dbRecipeIngredient!.Quantity.Should().Be(300);
        dbRecipeIngredient.Unit.Should().Be(MeasurementUnit.Gram);
    }

    public async Task InitializeAsync()
    {
        await Context.Ingredients.AddAsync(_existingIngredient);
        await Context.Categories.AddAsync(_category);
        await Context.Recipes.AddAsync(_recipe);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Recipes.RemoveRange(Context.Recipes);
        await Context.SaveChangesAsync();

        Context.Categories.RemoveRange(Context.Categories);
        Context.Ingredients.RemoveRange(Context.Ingredients);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }
}