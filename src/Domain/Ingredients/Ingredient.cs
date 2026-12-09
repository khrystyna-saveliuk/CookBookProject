namespace Domain.Ingredients;

public class Ingredient
{
    public IngredientId Id { get; }
    public string Name { get; }
    public DateTime CreatedAt { get; }

    private Ingredient(IngredientId id, string name, DateTime createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public static Ingredient New(IngredientId id, string name)
        => new(id, name, DateTime.UtcNow);
}