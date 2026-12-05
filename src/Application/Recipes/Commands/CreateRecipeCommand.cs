using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Recipes.Exceptions;
using Domain.Categories;
using Domain.Recipes;
using LanguageExt;
using MediatR;

namespace Application.Recipes.Commands;

public record CreateRecipeCommand : IRequest<Either<RecipeException, Recipe>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> CategoryIds { get; init; }
    public RecipeDetails? Details { get; init; }
}
public class CreateRecipeCommandHandler(
    IRecipeRepository recipeRepository,
    ICategoryRepository categoryRepository,
    IEmailSendingService emailSendingService)
    : IRequestHandler<CreateRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        CreateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var title = request.Title.Trim();
        var existingRecipe = await recipeRepository.GetByTitle(title, cancellationToken);

        return await existingRecipe.MatchAsync(
            r => new RecipeAlreadyExistsException(r.Id),
            () => CheckCategoriesAndCreate(request, title, cancellationToken));
    }

    private async Task<Either<RecipeException, Recipe>> CheckCategoriesAndCreate(
        CreateRecipeCommand request,
        string title,
        CancellationToken cancellationToken)
    {
        var categoryIds = request.CategoryIds.Distinct().Select(x => new CategoryId(x)).ToList();
        var missingCategories = await FindMissingCategories(categoryIds, cancellationToken);

        return await missingCategories.MatchAsync(
            error => error,
            () => CreateEntity(request, title, categoryIds, cancellationToken));
    }

    private async Task<Option<RecipeException>> FindMissingCategories(
        IReadOnlyList<CategoryId> categoryIds,
        CancellationToken cancellationToken)
    {
        var foundCategories = await categoryRepository.GetByIds(categoryIds, cancellationToken);
        var missingIds = categoryIds.Except(foundCategories.Select(c => c.Id)).ToList();

        return missingIds.Any()
            ? Option<RecipeException>.Some(new RecipeCategoriesNotFoundException(RecipeId.Empty(), missingIds))
            : Option<RecipeException>.None;
    }

    private async Task<Either<RecipeException, Recipe>> CreateEntity(
        CreateRecipeCommand request,
        string title,
        IReadOnlyList<CategoryId> categoryIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var recipe = Recipe.New(RecipeId.New(), title, request.Description, request.Details ?? RecipeDetails.Empty());
            recipe.SetCategories(categoryIds);

            var createdRecipe = await recipeRepository.Add(recipe, cancellationToken);
            await emailSendingService.SendRecipeCreatedAsync(createdRecipe, cancellationToken);

            return createdRecipe;
        }
        catch (Exception exception)
        {
            return new RecipeUnhandledException(RecipeId.Empty(), exception);
        }
    }
}