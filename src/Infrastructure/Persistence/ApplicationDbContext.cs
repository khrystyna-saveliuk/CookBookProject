using System.Reflection;
using Domain.Categories;
using Domain.Ingredients;
using Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories { get; init; }
    public DbSet<Recipe> Recipes { get; init; }
    public DbSet<RecipeCategory> RecipeCategories { get; init; }
    public DbSet<RecipePhoto> RecipePhotos { get; init; }
    public DbSet<Ingredient> Ingredients { get; init; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}