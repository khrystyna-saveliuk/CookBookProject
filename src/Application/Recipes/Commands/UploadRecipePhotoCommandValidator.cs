using FluentValidation;

namespace Application.Recipes.Commands;

public class UploadRecipePhotoCommandValidator : AbstractValidator<UploadRecipePhotoCommand>
{
    public UploadRecipePhotoCommandValidator()
    {
        RuleFor(x => x.RecipeId).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.FileStream).NotNull();
    }
}