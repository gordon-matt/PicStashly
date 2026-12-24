using Microsoft.Extensions.Configuration;

namespace PicStashly.Data.MySql;

public class ApplicationDbContextFactory(IConfiguration configuration) : IDbContextFactory
{
    private DbContextOptions<ApplicationDbContext> Options
        => field ??= BuildOptions(configuration.GetConnectionString("DefaultConnection"));

    public DbContext GetContext() => new ApplicationDbContext(Options);

    public DbContext GetContext(string connectionString) => new ApplicationDbContext(BuildOptions(connectionString));

    private DbContextOptions<ApplicationDbContext> BuildOptions(string? connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        if (string.IsNullOrEmpty(connectionString))
        {
            optionsBuilder.UseInMemoryDatabase("PicStashlyDb");
        }
        else
        {
            optionsBuilder.UseMySql(connectionString, MySqlServerVersions.Resolve(configuration[MySqlServerVersions.ConfigurationKey]), mySql =>
                mySql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.GetName().Name));
        }

        return optionsBuilder.Options;
    }
}