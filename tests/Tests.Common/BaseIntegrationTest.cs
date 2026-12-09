using Application.Common.Interfaces.Services;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common.TestDoubles;
using Xunit;

namespace Tests.Common;

public abstract class BaseIntegrationTest  : IClassFixture<IntegrationTestWebFactory>
{
    protected readonly ApplicationDbContext Context;
    protected readonly HttpClient Client;
    protected readonly InMemoryEmailSendingService EmailSendingService;

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        var scope = factory.Services.CreateScope();

        Context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Client = factory.CreateClient();
        EmailSendingService = (InMemoryEmailSendingService)factory.Services.GetRequiredService<IEmailSendingService>();
    }
}