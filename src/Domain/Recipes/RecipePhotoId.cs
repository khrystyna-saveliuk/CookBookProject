namespace Domain.Recipes;

public record RecipePhotoId(Guid Value)
{
    public static RecipePhotoId Empty() => new(Guid.Empty);
    public static RecipePhotoId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}