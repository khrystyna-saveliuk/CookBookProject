using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Recipes.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("recipes")]
[ApiController]
public class RecipesController(ISender sender, IRecipeQueries recipeQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RecipeDto>>> GetRecipes(CancellationToken cancellationToken)
    {
        var recipes = await recipeQueries.GetAll(cancellationToken);

        return recipes.Select(RecipeDto.FromDomainModel).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<RecipeDto>> CreateRecipe(
        [FromBody] CreateRecipeDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateRecipeCommand
        {
            Title = request.Title,
            Description = request.Description,
            CategoryIds = request.CategoryIds,
            Details = request.Details?.ToDomainModel()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<RecipeDto>>(
            r => RecipeDto.FromDomainModel(r),
            e => e.ToObjectResult());
    }
}