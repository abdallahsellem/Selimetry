using Microsoft.EntityFrameworkCore;
using Selimetry.Models;
namespace Selimetry.DBContext
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Log> Logs { get; set; }
        public DbSet<Metric> Metrics { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Add entity configurations here if needed
        }   
    }
}
