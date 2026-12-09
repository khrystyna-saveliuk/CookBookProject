using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Recipes;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RecipeRepository(ApplicationDbContext context) : IRecipeRepository, IRecipeQueries
{
     public async Task<IReadOnlyList<Recipe>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Recipes
            .AsNoTracking()
            .Include(x => x.RecipeCategories).ThenInclude(x => x.Category)
            .Include(x => x.RecipeIngredients).ThenInclude(x => x.Ingredient)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Recipe>> GetById(RecipeId id, CancellationToken cancellationToken)
    {
        var entity = await context.Recipes
            .Include(x => x.RecipeCategories)
            .Include(x => x.RecipeIngredients)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Recipe>.None;
    }

    public async Task<Option<Recipe>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Recipes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);

        return entity ?? Option<Recipe>.None;
    }

    public async Task<Recipe> Add(Recipe recipe, CancellationToken cancellationToken)
    {
        await context.Recipes.AddAsync(recipe, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        await LoadRelated(recipe, cancellationToken);

        return recipe;
    }

    public async Task<Recipe> Update(Recipe recipe, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        await LoadRelated(recipe, cancellationToken);

        return recipe;
    }

    public async Task Delete(Recipe recipe, CancellationToken cancellationToken)
    {
        context.Recipes.Remove(recipe);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task LoadRelated(Recipe recipe, CancellationToken cancellationToken)
    {
        foreach (var recipeCategory in recipe.RecipeCategories)
        {
            await context.Entry(recipeCategory).Reference(x => x.Category).LoadAsync(cancellationToken);
        }

        foreach (var recipeIngredient in recipe.RecipeIngredients)
        {
            await context.Entry(recipeIngredient).Reference(x => x.Ingredient).LoadAsync(cancellationToken);
        }
    }
}