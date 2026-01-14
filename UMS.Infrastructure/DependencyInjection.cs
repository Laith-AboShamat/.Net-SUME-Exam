using System.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UMS.Application.Interfaces;
using UMS.Infrastructure.Persistence;
using UMS.Infrastructure.Persistence.Seeds;
using UMS.Infrastructure.Repositories;

namespace UMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Data Source=ums.db";

        services.AddDbContext<UniversityDbContext>(options =>
        {
            options.UseSqlite(connectionString);
        });

        services.AddScoped<IUniversityRepository, UniversityRepository>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider provider, CancellationToken cancellationToken = default)
    {
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<UniversityDbContext>();

        await context.Database.MigrateAsync(cancellationToken);
        await UniversityDbContextSeeder.SeedAsync(context);
    }
}
