using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Ingredients;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class IngredientRepository(ApplicationDbContext context) : IIngredientRepository, IIngredientQueries
{
    public async Task<IReadOnlyList<Ingredient>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Ingredients.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);
    }

    public async Task<Option<Ingredient>> GetById(IngredientId id, CancellationToken cancellationToken)
    {
        var entity = await context.Ingredients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity ?? Option<Ingredient>.None;
    }

    public async Task<Option<Ingredient>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Ingredients.AsNoTracking().FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        return entity ?? Option<Ingredient>.None;
    }

    public async Task<Ingredient> Add(Ingredient ingredient, CancellationToken cancellationToken)
    {
        await context.Ingredients.AddAsync(ingredient, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return ingredient;
    }
}