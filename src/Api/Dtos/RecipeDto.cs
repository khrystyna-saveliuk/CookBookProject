using Domain.Recipes;

namespace Api.Dtos;

public record RecipeDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    RecipeDetailsDto Details,
    IReadOnlyList<CategoryDto> Categories,
    IReadOnlyList<RecipeIngredientDto> Ingredients)
{
    public static RecipeDto FromDomainModel(Recipe recipe)
        => new(
            recipe.Id.Value,
            recipe.Title,
            recipe.Description,
            recipe.CreatedAt,
            recipe.UpdatedAt,
            RecipeDetailsDto.FromDomainModel(recipe.Details),
            recipe.RecipeCategories
                .Where(rc => rc.Category is not null)
                .Select(rc => CategoryDto.FromDomainModel(rc.Category!))
                .ToList(),
            recipe.RecipeIngredients.Select(RecipeIngredientDto.FromDomainModel).ToList());
}

public record RecipeDetailsDto(int? CookingTimeMinutes, int? Servings, int? Calories)
{
    public static RecipeDetailsDto FromDomainModel(RecipeDetails details)
        => new(details.CookingTimeMinutes, details.Servings, details.Calories);

    public RecipeDetails ToDomainModel()
        => RecipeDetails.New(CookingTimeMinutes, Servings, Calories);
}

public record CreateRecipeDto(
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    RecipeDetailsDto? Details);
    
public record UpdateRecipeDto(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    RecipeDetailsDto? Details);
    
public record RecipePhotoDto(Guid Id, string OriginalName, Guid RecipeId, string FilePath)
{
    public static RecipePhotoDto FromDomainModel(RecipePhoto photo)
        => new(photo.Id.Value, photo.OriginalName, photo.RecipeId.Value, photo.FilePath);
}