using Domain.Ingredients;
using Domain.Recipes;

namespace Api.Dtos;

public record IngredientDto(Guid Id, string Name, DateTime CreatedAt)
{
    public static IngredientDto FromDomainModel(Ingredient ingredient)
        => new(ingredient.Id.Value, ingredient.Name, ingredient.CreatedAt);
}

public record CreateIngredientDto(string Name);

public record RecipeIngredientDto(Guid IngredientId, string? Name, decimal Quantity, string Unit)
{
    public static RecipeIngredientDto FromDomainModel(RecipeIngredient recipeIngredient)
        => new(
            recipeIngredient.IngredientId.Value,
            recipeIngredient.Ingredient?.Name,
            recipeIngredient.Quantity,
            recipeIngredient.Unit.ToString());
}

public record AddRecipeIngredientDto(Guid IngredientId, decimal Quantity, MeasurementUnit Unit);