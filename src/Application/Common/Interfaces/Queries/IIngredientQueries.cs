using Domain.Ingredients;

namespace Application.Common.Interfaces.Queries;

public interface IIngredientQueries
{
    Task<IReadOnlyList<Ingredient>> GetAll(CancellationToken cancellationToken);
}