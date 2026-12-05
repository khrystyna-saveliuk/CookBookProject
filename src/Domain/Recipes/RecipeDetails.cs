namespace Domain.Recipes;

public class RecipeDetails
{
    public int? CookingTimeMinutes { get; private set; }
    public int? Servings { get; private set; }
    public int? Calories { get; private set; }

    private RecipeDetails(int? cookingTimeMinutes, int? servings, int? calories)
    {
        CookingTimeMinutes = cookingTimeMinutes;
        Servings = servings;
        Calories = calories;
    }

    public static RecipeDetails New(int? cookingTimeMinutes, int? servings, int? calories)
        => new(cookingTimeMinutes, servings, calories);

    public static RecipeDetails Empty() => new(null, null, null);
}