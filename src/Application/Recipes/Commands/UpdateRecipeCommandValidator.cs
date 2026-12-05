using FluentValidation;

namespace Application.Recipes.Commands;

public class UpdateRecipeCommandValidator: AbstractValidator<UpdateRecipeCommand>
{
    public UpdateRecipeCommandValidator()
    {
        RuleFor(x => x.RecipeId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(255);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(3).MaximumLength(500);
        RuleFor(x => x.CategoryIds).NotEmpty();
        RuleForEach(x => x.CategoryIds).NotEmpty();
    }
}