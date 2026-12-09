using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning)));

        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddScoped<CategoryRepository>();
        services.AddScoped<ICategoryRepository>(provider => provider.GetRequiredService<CategoryRepository>());
        services.AddScoped<ICategoryQueries>(provider => provider.GetRequiredService<CategoryRepository>());
        services.AddScoped<RecipeRepository>();
        services.AddScoped<IRecipeRepository>(provider => provider.GetRequiredService<RecipeRepository>());
        services.AddScoped<IRecipeQueries>(provider => provider.GetRequiredService<RecipeRepository>());
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IRecipePhotoRepository, RecipePhotoRepository>();
        services.AddScoped<IngredientRepository>();
        services.AddScoped<IIngredientRepository>(provider => provider.GetRequiredService<IngredientRepository>());
        services.AddScoped<IIngredientQueries>(provider => provider.GetRequiredService<IngredientRepository>());
    }
}