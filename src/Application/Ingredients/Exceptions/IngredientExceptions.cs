using Domain.Ingredients;

namespace Application.Ingredients.Exceptions;

public abstract class IngredientException(IngredientId ingredientId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public IngredientId IngredientId { get; } = ingredientId;
}

public class IngredientAlreadyExistsException(IngredientId ingredientId)
    : IngredientException(ingredientId, $"Ingredient already exists under id {ingredientId}");

public class IngredientNotFoundException(IngredientId ingredientId)
    : IngredientException(ingredientId, $"Ingredient not found under id {ingredientId}");

public class IngredientUnhandledException(IngredientId ingredientId, Exception? innerException = null)
    : IngredientException(ingredientId, $"Unhandled exception for ingredient {ingredientId}", innerException);