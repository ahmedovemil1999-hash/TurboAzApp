using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.Entities.Concrete;

namespace TurboAzApp.DataAccess
{
    public class TurboDbContext :DbContext
    {
        public DbSet<BanType> BanTypes { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<CarFeature> CarFeatures { get; set; }
        public DbSet<City> Cities { get; set; } 
        public DbSet<Feature> Features { get; set; }
        public DbSet<FuelType> FuelTypes { get; set; }
        public DbSet<VehicleModel> VehicleModels { get; set; }
        public DbSet<Transmission> Transmissions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Color> Colors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=TurboAzDb;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<CarFeature>()
                .HasKey(cf => new { cf.CarId, cf.FeatureId });

            modelBuilder.Entity<Car>()
                .Property(c => c.Mileage)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Car>()
        .Property(c => c.Price)
        .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Brand>()
                .Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<VehicleModel>()
                .Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.City)
                .WithMany(ct => ct.Cars)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }



    }
}
