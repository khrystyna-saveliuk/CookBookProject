using Domain.Recipes;

namespace Application.Common.Interfaces.Queries;

public interface IRecipeQueries
{
    Task<IReadOnlyList<Recipe>> GetAll(CancellationToken cancellationToken);
}