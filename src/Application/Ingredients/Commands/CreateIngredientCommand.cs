using Application.Common.Interfaces.Repositories;
using Application.Ingredients.Exceptions;
using Domain.Ingredients;
using LanguageExt;
using MediatR;

namespace Application.Ingredients.Commands;

public record CreateIngredientCommand : IRequest<Either<IngredientException, Ingredient>>
{
    public required string Name { get; init; }
}

public class CreateIngredientCommandHandler(IIngredientRepository ingredientRepository)
    : IRequestHandler<CreateIngredientCommand, Either<IngredientException, Ingredient>>
{
    public async Task<Either<IngredientException, Ingredient>> Handle(
        CreateIngredientCommand request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        var existingIngredient = await ingredientRepository.GetByName(name, cancellationToken);

        return await existingIngredient.MatchAsync(
            i => new IngredientAlreadyExistsException(i.Id),
            () => CreateEntity(name, cancellationToken));
    }

    private async Task<Either<IngredientException, Ingredient>> CreateEntity(
        string name,
        CancellationToken cancellationToken)
    {
        try
        {
            var ingredient = Ingredient.New(IngredientId.New(), name);
            return await ingredientRepository.Add(ingredient, cancellationToken);
        }
        catch (Exception exception)
        {
            return new IngredientUnhandledException(IngredientId.Empty(), exception);
        }
    }
}