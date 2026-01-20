using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FitTrackerBackend.Infrastructure.Persistence
{
    public class FitTrackDbContextFactory
        : IDesignTimeDbContextFactory<FitTrackDbContext>
    {
        public FitTrackDbContext CreateDbContext(string[] args)
        {
            // Build configuration
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            // Get connection string
            var optionsBuilder = new DbContextOptionsBuilder<FitTrackDbContext>();
            optionsBuilder.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
            );

            return new FitTrackDbContext(optionsBuilder.Options);
        }
    }
}
