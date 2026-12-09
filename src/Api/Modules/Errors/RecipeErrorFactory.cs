using Application.Recipes.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RecipeErrorFactory
{
    public static ObjectResult ToObjectResult(this RecipeException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                RecipeAlreadyExistsException => StatusCodes.Status409Conflict,
                RecipeNotFoundException => StatusCodes.Status404NotFound,
                RecipeCategoriesNotFoundException => StatusCodes.Status404NotFound,
                RecipeUnhandledException => StatusCodes.Status500InternalServerError,
                RecipeIngredientNotFoundException => StatusCodes.Status404NotFound,
                RecipeIngredientAlreadyAddedException => StatusCodes.Status409Conflict,
                _ => throw new NotImplementedException("Recipe error handler is not implemented.")
            }
        };
    }
}