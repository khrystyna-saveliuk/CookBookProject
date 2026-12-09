using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;
using Domain.Recipes;

namespace Tests.Common.TestDoubles;

public class InMemoryEmailSendingService: IEmailSendingService
{
    public ConcurrentBag<string> SentNotifications { get; } = [];

    public Task SendRecipeCreatedAsync(Recipe recipe, CancellationToken cancellationToken)
    {
        SentNotifications.Add(recipe.Title);
        return Task.CompletedTask;
    }
}