namespace Domain.Recipes;

public class Recipe
{
    public RecipeId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    public RecipeDetails Details { get; private set; } = RecipeDetails.Empty();

    public ICollection<RecipeCategory> RecipeCategories { get; private set; } = [];
    public ICollection<RecipePhoto> Photos { get; private set; } = [];

    private Recipe(RecipeId id, string title, string description, DateTime createdAt, DateTime? updatedAt)
    {
        Id = id;
        Title = title;
        Description = description;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Recipe New(RecipeId id, string title, string description, RecipeDetails details)
        => new(id, title, description, DateTime.UtcNow, null)
        {
            Details = details
        };

    public void UpdateDetails(string title, string description, RecipeDetails details)
    {
        Title = title;
        Description = description;
        Details = details;
        UpdatedAt = DateTime.UtcNow;
    }
}