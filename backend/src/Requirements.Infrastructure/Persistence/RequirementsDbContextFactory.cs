using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Requirements.Infrastructure.Persistence;

public sealed class RequirementsDbContextFactory : IDesignTimeDbContextFactory<RequirementsDbContext>
{
    public RequirementsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RequirementsDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=requirements_db;Username=postgres;Password=postgres")
            .UseSnakeCaseNamingConvention()
            .Options;

        return new RequirementsDbContext(options);
    }
}
