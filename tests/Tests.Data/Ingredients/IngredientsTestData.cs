using Domain.Ingredients;

namespace Tests.Data.Ingredients;

public static class IngredientsTestData
{
    public static Ingredient FirstTestIngredient() => Ingredient.New(IngredientId.New(), "Буряк");
}