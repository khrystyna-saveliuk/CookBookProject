namespace Domain.Recipes;

public class RecipePhoto
{
    public RecipePhotoId Id { get; }
    public string OriginalName { get; }
    public RecipeId RecipeId { get; }

    public Recipe? Recipe { get; private set; }

    public string FilePath => $"{RecipeId}/{Id}{Path.GetExtension(OriginalName)}";

    private RecipePhoto(RecipePhotoId id, string originalName, RecipeId recipeId)
    {
        Id = id;
        OriginalName = originalName;
        RecipeId = recipeId;
    }

    public static RecipePhoto New(RecipePhotoId id, string originalName, RecipeId recipeId)
        => new(id, originalName, recipeId);
}