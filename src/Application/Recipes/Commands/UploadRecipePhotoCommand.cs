using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Recipes.Exceptions;
using Domain.Recipes;
using LanguageExt;
using MediatR;

namespace Application.Recipes.Commands;

public record UploadRecipePhotoCommand: IRequest<Either<RecipeException, RecipePhoto>>
{
    public required Guid RecipeId { get; init; }
    public required string FileName { get; init; }
    public required Stream FileStream { get; init; }
}

public class UploadRecipePhotoCommandHandler(
    IRecipeRepository recipeRepository,
    IRecipePhotoRepository recipePhotoRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadRecipePhotoCommand, Either<RecipeException, RecipePhoto>>
{
    public async Task<Either<RecipeException, RecipePhoto>> Handle(
        UploadRecipePhotoCommand request,
        CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(request.RecipeId);
        var recipe = await recipeRepository.GetById(recipeId, cancellationToken);

        return await recipe.MatchAsync(
            r => UploadPhoto(r, request, cancellationToken),
            () => new RecipeNotFoundException(recipeId));
    }

    private async Task<Either<RecipeException, RecipePhoto>> UploadPhoto(
        Recipe recipe,
        UploadRecipePhotoCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var photo = RecipePhoto.New(RecipePhotoId.New(), request.FileName, recipe.Id);
            await recipePhotoRepository.Add(photo, cancellationToken);
            await fileStorage.UploadAsync(request.FileStream, photo.FilePath, cancellationToken);

            return photo;
        }
        catch (Exception exception)
        {
            return new RecipeUnhandledException(recipe.Id, exception);
        }
    }
}