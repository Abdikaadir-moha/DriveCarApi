using DriveCarSolutionApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DriveCarSolutionApi.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Define DbSets for your entities
        public DbSet<Customers> Customers { get; set; }
        public DbSet<Vehicles> Vehicles { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<VehicleServices> VehicleServices { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed roles
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole { Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Name = "Staff", NormalizedName = "STAFF" },
                new IdentityRole { Name = "User", NormalizedName = "USER" }
            );

            // Seed data for ServiceTypes table
            modelBuilder.Entity<ServiceType>().HasData(
                new ServiceType { Id = 1, Name = "Oil change" },
                new ServiceType { Id = 2, Name = "Car Wash" },
                new ServiceType { Id = 3, Name = "Tire Alignment" },
                new ServiceType { Id = 4, Name = "Brake inspection" },
                new ServiceType { Id = 5, Name = "Battery Replacement" },
                new ServiceType { Id = 6, Name = "Diagnostic Scan" }
            );
        }
    }
}
