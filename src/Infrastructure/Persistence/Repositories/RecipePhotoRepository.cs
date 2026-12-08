using Application.Common.Interfaces.Repositories;
using Domain.Recipes;

namespace Infrastructure.Persistence.Repositories;

public class RecipePhotoRepository(ApplicationDbContext context) : IRecipePhotoRepository
{
    public async Task<RecipePhoto> Add(RecipePhoto photo, CancellationToken cancellationToken)
    {
        await context.RecipePhotos.AddAsync(photo, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return photo;
    }
}