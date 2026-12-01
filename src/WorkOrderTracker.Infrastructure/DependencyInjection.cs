using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkOrderTracker.Core.Interfaces;
using WorkOrderTracker.Infrastructure.Data;
using WorkOrderTracker.Infrastructure.Services;

namespace WorkOrderTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var provider = config["Database:Provider"] ?? "Sqlite";
        var connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");

        services.AddDbContext<AppDbContext>(options =>
        {
            switch (provider.ToLowerInvariant())
            {
                case "sqlite":
                    options.UseSqlite(connectionString);
                    break;
                case "sqlserver":
                    options.UseSqlServer(connectionString);
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Unknown Database:Provider '{provider}'. Use 'Sqlite' or 'SqlServer'.");
            }
        });

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IWorkOrderService, WorkOrderService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
