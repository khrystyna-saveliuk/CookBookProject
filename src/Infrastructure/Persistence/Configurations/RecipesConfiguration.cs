using Domain.Recipes;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class RecipesConfiguration: IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new RecipeId(x));

        builder.Property(x => x.Title).HasColumnType("varchar(255)").IsRequired();
        builder.HasIndex(x => x.Title).IsUnique();

        builder.Property(x => x.Description).HasColumnType("varchar(500)").IsRequired();

        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter()).IsRequired();
        builder.Property(x => x.UpdatedAt).HasConversion(new DateTimeUtcConverter());

        builder.OwnsOne(x => x.Details, detailsBuilder =>
        {
            detailsBuilder.ToJson("details");
            detailsBuilder.Property(x => x.CookingTimeMinutes).HasJsonPropertyName("cookingTimeMinutes");
            detailsBuilder.Property(x => x.Servings).HasJsonPropertyName("servings");
            detailsBuilder.Property(x => x.Calories).HasJsonPropertyName("calories");
        });
    }
}