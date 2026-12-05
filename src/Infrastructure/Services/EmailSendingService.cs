using Application.Common.Interfaces.Services;
using Domain.Recipes;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class EmailSendingService(ILogger<EmailSendingService> logger) : IEmailSendingService
{
    public Task SendRecipeCreatedAsync(Recipe recipe, CancellationToken cancellationToken)
    {
        logger.LogInformation("Email notification: recipe '{Title}' ({Id}) was created", recipe.Title, recipe.Id);
        return Task.CompletedTask;
    }
}