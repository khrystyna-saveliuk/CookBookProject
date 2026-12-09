using Domain.Ingredients;
using Domain.Recipes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class RecipeIngredientsConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        builder.HasKey(x => new { x.IngredientId, x.RecipeId });

        builder.Property(x => x.Quantity).HasPrecision(10, 2);
        builder.Property(x => x.Unit).HasConversion<string>().HasMaxLength(32);

        builder.Property(x => x.RecipeId).HasConversion(x => x.Value, x => new RecipeId(x));
        builder.HasOne(x => x.Recipe)
            .WithMany(x => x.RecipeIngredients)
            .HasForeignKey(x => x.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.IngredientId).HasConversion(x => x.Value, x => new IngredientId(x));
        builder.HasOne(x => x.Ingredient)
            .WithMany()
            .HasForeignKey(x => x.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}