using Microsoft.EntityFrameworkCore;
using PostgresMigrationDemo.Models;

namespace PostgresMigrationDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                // Use numeric for precision and scale on PostgreSQL
                entity.Property(e => e.Price).HasColumnType("numeric(18,2)");
                // Map DateTime to timestamptz for timezone-aware timestamps
                entity.Property(e => e.CreatedAt).HasColumnType("timestamp with time zone");
            });
        }
    }
}
