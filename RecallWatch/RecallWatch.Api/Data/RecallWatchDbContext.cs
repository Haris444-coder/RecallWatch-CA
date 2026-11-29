using Microsoft.EntityFrameworkCore;
using RecallWatch.Api.Models;

namespace RecallWatch.Api.Data
{
    // Connects the RecallWatch application to the SQL Server database.
    public class RecallWatchDbContext : DbContext
    {
        // Receives the database configuration from Program.cs.
        public RecallWatchDbContext(
            DbContextOptions<RecallWatchDbContext> options)
            : base(options)
        {
        }

        // Represents the Products table in SQL Server.
        public DbSet<Product> Products { get; set; }

        // Represents the Recalls table in SQL Server.
        public DbSet<Recall> Recalls { get; set; }

        // Represents the RetailerNotices table in SQL Server.
        public DbSet<RetailerNotice> RetailerNotices { get; set; }

        // Configures the relationships between the database tables.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // A product can have multiple recalls.
            // Prevents deleting a product that still has associated recalls.
            modelBuilder.Entity<Recall>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Recalls)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // A recall can have multiple retailer notices.
            // Prevents deleting a recall that still has associated notices.
            modelBuilder.Entity<RetailerNotice>()
                .HasOne(n => n.Recall)
                .WithMany(r => r.RetailerNotices)
                .HasForeignKey(n => n.RecallId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}