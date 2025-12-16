using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace RapidEFCoreProject.Features.DataAccess
{
    public class RapidEFCoreDbContextFactory : IDesignTimeDbContextFactory<RapidEFCoreDbContext>
    {
        public RapidEFCoreDbContext CreateDbContext(string[] args)
        {
            // Build config so we can read connection string from appsettings.json
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<RapidEFCoreDbContext>();
            var connectionString = configuration.GetConnectionString("RappidEFCoreConnectionString");

            optionsBuilder.UseSqlServer(connectionString);

            return new RapidEFCoreDbContext(optionsBuilder.Options);
        }
    }
}
