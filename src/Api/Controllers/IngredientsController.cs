using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Ingredients.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("ingredients")]
[ApiController]
public class IngredientsController(ISender sender, IIngredientQueries ingredientQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IngredientDto>>> GetIngredients(CancellationToken cancellationToken)
    {
        var ingredients = await ingredientQueries.GetAll(cancellationToken);
        return ingredients.Select(IngredientDto.FromDomainModel).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<IngredientDto>> CreateIngredient(
        [FromBody] CreateIngredientDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateIngredientCommand { Name = request.Name };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<IngredientDto>>(
            i => IngredientDto.FromDomainModel(i),
            e => e.ToObjectResult());
    }
}