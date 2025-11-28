using Microsoft.EntityFrameworkCore;

namespace TaxManagementAPIBackend.Models
{
    public class AppDbContext:DbContext
    {
        public DbSet<Tax> Taxes { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // seed sample data
            modelBuilder.Entity<Tax>().HasData(
                new Tax { TaxFormId = 1, FormType = "ABC", FilingDate = new DateTime(2024, 6, 10), TotalTaxAmount = 1000m, UserId = "1" },
                new Tax { TaxFormId = 2, FormType = "DEF", FilingDate = new DateTime(2024, 6, 12), TotalTaxAmount = 2000m, UserId = "2" }
            );
        }
    }
}
