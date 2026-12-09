using Application.Common.Interfaces.Repositories;
using Application.Recipes.Exceptions;
using Domain.Ingredients;
using Domain.Recipes;
using LanguageExt;
using MediatR;

namespace Application.Recipes.Commands;

public record AddRecipeIngredientCommand : IRequest<Either<RecipeException, Recipe>>
{
    public required Guid RecipeId { get; init; }
    public required Guid IngredientId { get; init; }
    public required decimal Quantity { get; init; }
    public required MeasurementUnit Unit { get; init; }
}

public class AddRecipeIngredientCommandHandler(
    IRecipeRepository recipeRepository,
    IIngredientRepository ingredientRepository)
    : IRequestHandler<AddRecipeIngredientCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        AddRecipeIngredientCommand request,
        CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(request.RecipeId);
        var recipe = await recipeRepository.GetById(recipeId, cancellationToken);

        return await recipe.MatchAsync(
            r => CheckIngredient(r, request, cancellationToken),
            () => new RecipeNotFoundException(recipeId));
    }

    private async Task<Either<RecipeException, Recipe>> CheckIngredient(
        Recipe recipe,
        AddRecipeIngredientCommand request,
        CancellationToken cancellationToken)
    {
        var ingredientId = new IngredientId(request.IngredientId);
        var ingredient = await ingredientRepository.GetById(ingredientId, cancellationToken);

        return await ingredient.MatchAsync(
            i => CheckNotAdded(recipe, i, request, cancellationToken),
            () => new RecipeIngredientNotFoundException(recipe.Id, ingredientId));
    }

    private async Task<Either<RecipeException, Recipe>> CheckNotAdded(
        Recipe recipe,
        Ingredient ingredient,
        AddRecipeIngredientCommand request,
        CancellationToken cancellationToken)
    {
        Option<RecipeIngredient> alreadyAdded =
            recipe.RecipeIngredients.FirstOrDefault(x => x.IngredientId == ingredient.Id)
            ?? Option<RecipeIngredient>.None;

        return await alreadyAdded.MatchAsync(
            _ => new RecipeIngredientAlreadyAddedException(recipe.Id, ingredient.Id),
            () => AddIngredient(recipe, ingredient, request, cancellationToken));
    }

    private async Task<Either<RecipeException, Recipe>> AddIngredient(
        Recipe recipe,
        Ingredient ingredient,
        AddRecipeIngredientCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            recipe.AddIngredient(ingredient.Id, request.Quantity, request.Unit);
            return await recipeRepository.Update(recipe, cancellationToken);
        }
        catch (Exception exception)
        {
            return new RecipeUnhandledException(recipe.Id, exception);
        }
    }
}