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
    
    [HttpPut]
    public async Task<ActionResult<RecipeDto>> UpdateRecipe(
        [FromBody] UpdateRecipeDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateRecipeCommand
        {
            RecipeId = request.Id,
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

    [HttpDelete("{recipeId:guid}")]
    public async Task<ActionResult> DeleteRecipe(
        [FromRoute] Guid recipeId,
        CancellationToken cancellationToken)
    {
        var input = new DeleteRecipeCommand { RecipeId = recipeId };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
    
    [HttpPost("{recipeId:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<RecipePhotoDto>> UploadImage(
        [FromRoute] Guid recipeId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();

        var input = new UploadRecipePhotoCommand
        {
            RecipeId = recipeId,
            FileName = file.FileName,
            FileStream = stream
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<RecipePhotoDto>>(
            p => RecipePhotoDto.FromDomainModel(p),
            e => e.ToObjectResult());
    }
    [HttpPost("{recipeId:guid}/ingredients")]
    public async Task<ActionResult<RecipeDto>> AddIngredient(
        [FromRoute] Guid recipeId,
        [FromBody] AddRecipeIngredientDto request,
        CancellationToken cancellationToken)
    {
        var input = new AddRecipeIngredientCommand
        {
            RecipeId = recipeId,
            IngredientId = request.IngredientId,
            Quantity = request.Quantity,
            Unit = request.Unit
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<RecipeDto>>(
            r => RecipeDto.FromDomainModel(r),
            e => e.ToObjectResult());
    }
}