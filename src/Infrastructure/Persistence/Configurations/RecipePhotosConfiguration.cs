using Domain.Recipes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class RecipePhotosConfiguration: IEntityTypeConfiguration<RecipePhoto>
{
    public void Configure(EntityTypeBuilder<RecipePhoto> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new RecipePhotoId(x));

        builder.Property(x => x.OriginalName).HasColumnType("varchar(255)").IsRequired();

        builder.Property(x => x.RecipeId).HasConversion(x => x.Value, x => new RecipeId(x));
        builder.HasOne(x => x.Recipe)
            .WithMany(x => x.Photos)
            .HasForeignKey(x => x.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.FilePath);
    }
}