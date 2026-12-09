using Domain.Categories;
using Domain.Recipes;

namespace Tests.Data.Recipes;

public static class RecipesTestData
{
    public static Recipe FirstTestRecipe(CategoryId categoryId)
    {
        var recipe = Recipe.New(
            RecipeId.New(),
            "Борщ",
            "Класичний червоний борщ",
            RecipeDetails.New(90, 6, 300));

        recipe.SetCategories([categoryId]);
        return recipe;
    }

    public static RecipePhoto TestPhoto(RecipeId recipeId)
        => RecipePhoto.New(RecipePhotoId.New(), "borshch.jpg", recipeId);
}