using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SampleDataSeeding.Models;

namespace SampleDataSeeding.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // Seed data for Countries
            modelBuilder.Entity<Country>().HasData(
                new Country { Id = 1, Code = "US", Name = "United States" },
                new Country { Id = 2, Code = "CA", Name = "Canada" },
                new Country { Id = 3, Code = "MX", Name = "Mexico" },
                new Country { Id = 4, Code = "GB", Name = "United Kingdom" },
                new Country { Id = 5, Code = "FR", Name = "France" },
                new Country { Id = 6, Code = "DE", Name = "Germany" },
                new Country { Id = 7, Code = "JP", Name = "Japan" },
                new Country { Id = 8, Code = "CN", Name = "China" },
                new Country { Id = 9, Code = "IN", Name = "India" },
                new Country { Id = 10, Code = "BR", Name = "Brazil" }
            );
        }

        public DbSet<Country> Countries { get; set; }
    }
}
