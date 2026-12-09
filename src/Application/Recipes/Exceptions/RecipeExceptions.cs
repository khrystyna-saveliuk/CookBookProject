using Domain.Categories;
using Domain.Ingredients;
using Domain.Recipes;

namespace Application.Recipes.Exceptions;

public abstract class RecipeException(RecipeId recipeId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public RecipeId RecipeId { get; } = recipeId;
}

public class RecipeAlreadyExistsException(RecipeId recipeId)
    : RecipeException(recipeId, $"Recipe already exists under id {recipeId}");

public class RecipeNotFoundException(RecipeId recipeId)
    : RecipeException(recipeId, $"Recipe not found under id {recipeId}");

public class RecipeCategoriesNotFoundException(RecipeId recipeId, IReadOnlyList<CategoryId> categoryIds)
    : RecipeException(recipeId, $"Categories not found: {string.Join(", ", categoryIds)}")
{
    public IReadOnlyList<CategoryId> CategoryIds { get; } = categoryIds;
}

public class RecipeUnhandledException(RecipeId recipeId, Exception? innerException = null)
    : RecipeException(recipeId, $"Unhandled exception for recipe {recipeId}", innerException);
    
public class RecipeIngredientNotFoundException(RecipeId recipeId, IngredientId ingredientId)
    : RecipeException(recipeId, $"Ingredient not found under id {ingredientId}");

public class RecipeIngredientAlreadyAddedException(RecipeId recipeId, IngredientId ingredientId)
    : RecipeException(recipeId, $"Ingredient {ingredientId} is already added to recipe {recipeId}");