using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Requirements.Application.Abstractions;
using Requirements.Application.Services;
using Requirements.Infrastructure.Auth;
using Requirements.Infrastructure.Persistence;

namespace Requirements.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                               "Host=localhost;Port=5432;Database=requirements_db;Username=postgres;Password=postgres";

        services.AddDbContext<RequirementsDbContext>(options =>
            options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<RequirementsDbContext>());
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<DataSeeder>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IModuleService, ModuleService>();
        services.AddScoped<IRequirementService, RequirementService>();
        services.AddScoped<ITraceabilityService, TraceabilityService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IBaselineService, BaselineService>();
        services.AddScoped<ITestCaseService, TestCaseService>();

        return services;
    }
}
