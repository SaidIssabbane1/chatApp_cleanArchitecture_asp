using chatApp.Application.Common.Interfaces;
using chatApp.Domain.Constants;
using chatApp.Infrastructure.Data;
using chatApp.Infrastructure.Data.Interceptors;
using chatApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var useSqlite = string.Equals(configuration["DB_PROVIDER"], "sqlite", StringComparison.OrdinalIgnoreCase);
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (!useSqlite)
        {
            Guard.Against.Null(connectionString, message: "Connection string 'DefaultConnection' not found.");
        }

        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());

            if (useSqlite)
            {
                var sqlitePath = configuration["SQLITE_DB_PATH"] ?? "app.db";
                options.UseSqlite($"Data Source={sqlitePath}");
            }
            else
            {
                options.UseSqlServer(connectionString);
            }
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<ApplicationDbContextInitialiser>();

        services
            .AddDefaultIdentity<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddSingleton(TimeProvider.System);
        services.AddTransient<IIdentityService, IdentityService>();

        services.AddAuthorization(options =>
            options.AddPolicy(Policies.CanPurge, policy => policy.RequireRole(Roles.Administrator)));

        return services;
    }
}
