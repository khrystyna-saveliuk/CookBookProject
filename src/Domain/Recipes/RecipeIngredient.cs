using Domain.Ingredients;

namespace Domain.Recipes;

public class RecipeIngredient
{
    public RecipeId RecipeId { get; }
    public IngredientId IngredientId { get; }
    public decimal Quantity { get; }
    public MeasurementUnit Unit { get; }

    public Recipe? Recipe { get; private set; }
    public Ingredient? Ingredient { get; private set; }

    private RecipeIngredient(RecipeId recipeId, IngredientId ingredientId, decimal quantity, MeasurementUnit unit)
    {
        RecipeId = recipeId;
        IngredientId = ingredientId;
        Quantity = quantity;
        Unit = unit;
    }

    public static RecipeIngredient New(RecipeId recipeId, IngredientId ingredientId, decimal quantity, MeasurementUnit unit)
        => new(recipeId, ingredientId, quantity, unit);
}