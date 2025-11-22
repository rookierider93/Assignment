using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PostgresMigrationDemo.Data
{
    // Design-time factory so EF tools can create the DbContext when running migrations.
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Use a sensible default connection string; override with environment variable if needed.
            var conn = Environment.GetEnvironmentVariable("PG_CONNECTION")
                       ?? "Host=localhost;Port=57689;Database=productsdb;Username=postgres;Password=B3}g}9cWruBDJu1fukKHP5";

            var builder = new DbContextOptionsBuilder<AppDbContext>();
            builder.UseNpgsql(conn);
            return new AppDbContext(builder.Options);
        }
    }
}
