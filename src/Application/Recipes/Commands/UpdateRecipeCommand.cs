using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Recipes.Exceptions;
using Domain.Categories;
using Domain.Recipes;
using LanguageExt;
using MediatR;

namespace Application.Recipes.Commands;

public record UpdateRecipeCommand : IRequest<Either<RecipeException, Recipe>>
{
    public required Guid RecipeId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> CategoryIds { get; init; }
    public RecipeDetails? Details { get; init; }
}

public class UpdateRecipeCommandHandler(
    IRecipeRepository recipeRepository,
    ICategoryRepository categoryRepository,
    ITransactionService transactionService)
    : IRequestHandler<UpdateRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        UpdateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        await using var transaction = await transactionService.BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await UpdateRecipe(request, cancellationToken);

            await result.Match(
                _ => transaction.CommitAsync(cancellationToken),
                _ => transaction.RollbackAsync(cancellationToken));

            return result;
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new RecipeUnhandledException(new RecipeId(request.RecipeId), exception);
        }
    }

    private async Task<Either<RecipeException, Recipe>> UpdateRecipe(
        UpdateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(request.RecipeId);
        var recipe = await recipeRepository.GetById(recipeId, cancellationToken);

        return await recipe.MatchAsync(
            r => CheckTitle(r, request, cancellationToken),
            () => new RecipeNotFoundException(recipeId));
    }

    private async Task<Either<RecipeException, Recipe>> CheckTitle(
        Recipe recipe,
        UpdateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var title = request.Title.Trim();
        var recipeWithSameTitle = await recipeRepository.GetByTitle(title, cancellationToken);

        return await recipeWithSameTitle
            .Filter(r => r.Id != recipe.Id)
            .MatchAsync(
                r => new RecipeAlreadyExistsException(r.Id),
                () => CheckCategoriesAndUpdate(recipe, request, title, cancellationToken));
    }

    private async Task<Either<RecipeException, Recipe>> CheckCategoriesAndUpdate(
        Recipe recipe,
        UpdateRecipeCommand request,
        string title,
        CancellationToken cancellationToken)
    {
        var categoryIds = request.CategoryIds.Distinct().Select(x => new CategoryId(x)).ToList();
        var foundCategories = await categoryRepository.GetByIds(categoryIds, cancellationToken);
        var missingIds = categoryIds.Except(foundCategories.Select(c => c.Id)).ToList();

        var missingCategories = missingIds.Any()
            ? Option<RecipeException>.Some(new RecipeCategoriesNotFoundException(recipe.Id, missingIds))
            : Option<RecipeException>.None;

        return await missingCategories.MatchAsync(
            error => error,
            () => UpdateEntity(recipe, request, title, categoryIds, cancellationToken));
    }

    private async Task<Either<RecipeException, Recipe>> UpdateEntity(
        Recipe recipe,
        UpdateRecipeCommand request,
        string title,
        IReadOnlyList<CategoryId> categoryIds,
        CancellationToken cancellationToken)
    {
        recipe.UpdateDetails(title, request.Description, request.Details ?? RecipeDetails.Empty());
        recipe.SetCategories(categoryIds);

        return await recipeRepository.Update(recipe, cancellationToken);
    }
}