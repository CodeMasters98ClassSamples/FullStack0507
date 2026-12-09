using FullStack0507.MyApplication.Intefaces;
using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MyInfrastructure.Persistence.Contexts;
using FullStack0507.MyInfrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FullStack0507.MyInfrastructure;

public static class ConfigureLayer
{
    /// <summary>
    /// Applies the pending EF Core migrations, so the schema is always in sync with the model.
    /// Usage (in the startup project, after builder.Build()):
    /// <code>await app.Services.ApplyMigrationsAsync();</code>
    /// </summary>
    public static async Task ApplyMigrationsAsync(this IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if ((await dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).Any())
        {
            await dbContext.Database.MigrateAsync(cancellationToken);
        }
    }

    public static void ApplyMigrations(this IServiceProvider serviceProvider)
        => serviceProvider.ApplyMigrationsAsync().GetAwaiter().GetResult();

    /// <summary>
    /// Same as <see cref="ApplyMigrationsAsync"/> but retries until the database accepts connections.
    /// A containerized SQL Server (docker compose) needs a few seconds to finish starting up,
    /// so the API must not give up on the first failed attempt.
    /// </summary>
    public static async Task ApplyMigrationsWithRetryAsync(
        this IServiceProvider serviceProvider,
        ILogger logger,
        int maxAttempts = 10,
        TimeSpan? delay = null,
        CancellationToken cancellationToken = default)
    {
        TimeSpan retryDelay = delay ?? TimeSpan.FromSeconds(5);

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await serviceProvider.ApplyMigrationsAsync(cancellationToken);
                logger.LogInformation("Database migrations are up to date.");
                return;
            }
            catch (Exception exception) when (attempt < maxAttempts && !cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(exception,
                    "Database is not ready (attempt {Attempt}/{MaxAttempts}); retrying in {Delay} seconds.",
                    attempt, maxAttempts, retryDelay.TotalSeconds);

                await Task.Delay(retryDelay, cancellationToken);
            }
        }

        //Last attempt: let the exception escape so a broken database fails the startup fast.
        await serviceProvider.ApplyMigrationsAsync(cancellationToken);
    }

    /// <summary>
    /// Registers the write context plus the read-only context.
    /// <paramref name="readonlyConnectionString"/> is optional: when it is not configured the
    /// read-only context falls back to the write connection string (and only its NoTracking /
    /// SaveChanges guard protects the data), so a deployment without a read-only login still works.
    /// </summary>
    public static IServiceCollection AddMyInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string? readonlyConnectionString = null)
    {
        services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

        string readOnlyConnection = string.IsNullOrWhiteSpace(readonlyConnectionString)
            ? connectionString
            : readonlyConnectionString;

        //Queries through this context are never tracked, so a read path cannot mark an entity as
        //Modified; SaveChanges is guarded as well (see AppDbContextReadonly).
        services.AddDbContext<AppDbContextReadonly>(options =>
                options.UseSqlServer(readOnlyConnection)
                    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

        //bool develop = true;
        //if (develop)
        //{
        //    services.AddDbContext<AppDbContext>(options =>
        //        options.UseInMemoryDatabase("AppDbContextInMemory"));
        //}
        //else
        //{
        //    services.AddDbContext<AppDbContext>(options =>
        //        options.UseSqlServer(connectionString));
        //}

        services.AddScoped<IProductService, ProductService>();

        //services.AddHealthChecks()
        //.AddCheck("Sample", () => HealthCheckResult.Healthy("A healthy result."))
        //.AddDbContextCheck<AppDbContext>("Database");

        return services;
    }
}
