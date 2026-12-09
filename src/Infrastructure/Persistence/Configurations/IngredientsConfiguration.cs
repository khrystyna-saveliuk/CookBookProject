using Domain.Ingredients;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class IngredientsConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new IngredientId(x));

        builder.Property(x => x.Name).HasColumnType("varchar(255)").IsRequired();
        builder.HasIndex(x => x.Name).IsUnique();

        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter());
    }
}