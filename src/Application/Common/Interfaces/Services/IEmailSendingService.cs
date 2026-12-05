using Domain.Recipes;

namespace Application.Common.Interfaces.Services;

public interface IEmailSendingService
{
    Task SendRecipeCreatedAsync(Recipe recipe, CancellationToken cancellationToken);
}