using FluentValidation;

namespace Application.Recipes.Commands;

public class CreateRecipeCommandValidator : AbstractValidator<CreateRecipeCommand>
{
    public CreateRecipeCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(255);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(3).MaximumLength(500);
        RuleFor(x => x.CategoryIds).NotEmpty();
        RuleForEach(x => x.CategoryIds).NotEmpty();
    }
}