using Domain.Categories;

namespace Domain.Recipes;

public class RecipeCategory
{
    public RecipeId RecipeId { get; }
    public CategoryId CategoryId { get; }

    public Recipe? Recipe { get; private set; }
    public Category? Category { get; private set; }

    private RecipeCategory(RecipeId recipeId, CategoryId categoryId)
    {
        RecipeId = recipeId;
        CategoryId = categoryId;
    }

    public static RecipeCategory New(RecipeId recipeId, CategoryId categoryId)
        => new(recipeId, categoryId);
}