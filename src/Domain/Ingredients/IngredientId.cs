namespace Domain.Ingredients;

public record IngredientId(Guid Value)
{
    public static IngredientId Empty() => new(Guid.Empty);
    public static IngredientId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}