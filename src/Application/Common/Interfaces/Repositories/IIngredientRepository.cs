using Domain.Ingredients;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IIngredientRepository
{
    Task<Option<Ingredient>> GetById(IngredientId id, CancellationToken cancellationToken);
    Task<Option<Ingredient>> GetByName(string name, CancellationToken cancellationToken);
    Task<Ingredient> Add(Ingredient ingredient, CancellationToken cancellationToken);
}