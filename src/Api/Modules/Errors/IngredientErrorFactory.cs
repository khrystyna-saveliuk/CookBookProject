using Application.Ingredients.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class IngredientErrorFactory
{
    public static ObjectResult ToObjectResult(this IngredientException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                IngredientAlreadyExistsException => StatusCodes.Status409Conflict,
                IngredientNotFoundException => StatusCodes.Status404NotFound,
                IngredientUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Ingredient error handler is not implemented.")
            }
        };
    }
}