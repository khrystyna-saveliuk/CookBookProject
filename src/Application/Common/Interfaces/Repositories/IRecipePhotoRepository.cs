using Domain.Recipes;

namespace Application.Common.Interfaces.Repositories;

public interface IRecipePhotoRepository
{
    Task<RecipePhoto> Add(RecipePhoto photo, CancellationToken cancellationToken);
}