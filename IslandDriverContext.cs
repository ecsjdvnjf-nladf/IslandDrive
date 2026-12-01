using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentalDriver.Models;

namespace RentalDriver
{
    public class IslandDriverContext : IdentityDbContext<Applicationuser>
    {
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Booking> Bookings => Set<Booking>();

        public IslandDriverContext(DbContextOptions<IslandDriverContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Entity<Vehicle>()
                .HasOne(v => v.VehicleCategory)
                .WithMany(c => c.Vehicles)
                .HasForeignKey(v => v.VehicleCategoryId);

            mb.Entity<VehiclePhoto>()
                .HasOne(p => p.Vehicle)
                .WithMany(v => v.VehiclePhotos)
                .HasForeignKey(p => p.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<Booking>()
                .HasOne(b => b.Vehicle)
                .WithMany()
                .HasForeignKey(b => b.VehicleId);

            mb.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany()
                .HasForeignKey(b => b.CustomerId);

            mb.Entity<Booking>()
                .HasOne(b => b.CheckoutAgent)
                .WithMany()
                .HasForeignKey(b => b.CheckoutAgentId);

            mb.Entity<Booking>()
                .HasOne(b => b.CheckinAgent)
                .WithMany()
                .HasForeignKey(b => b.CheckinAgentId);

            mb.Entity<Booking>()
                .HasOne(b => b.PromoCode)
                .WithMany(p => p.Bookings)
                .HasForeignKey(b => b.PromoCodeId);

            mb.Entity<BookingExtra>()
                .HasOne(be => be.Booking)
                .WithMany(b => b.BookingExtras)
                .HasForeignKey(be => be.BookingId);

            mb.Entity<BookingExtra>()
                .HasOne(be => be.Extra)
                .WithMany(e => e.BookingExtras)
                .HasForeignKey(be => be.ExtraId);

            mb.Entity<Vehicle>(e =>
            {
                e.Property(b => b.LicensePlate).HasMaxLength(13);
                e.HasIndex(b => b.LicensePlate).IsUnique();
            });

            mb.Entity<VehicleCategory>().HasData(
                new VehicleCategory { Id = 1, Name = "Economy" },
                new VehicleCategory { Id = 2, Name = "Compact" },
                new VehicleCategory { Id = 3, Name = "Midsize" },
                new VehicleCategory { Id = 4, Name = "Fullsize" },
                new VehicleCategory { Id = 5, Name = "Luxury" },
                new VehicleCategory { Id = 6, Name = "SUV" },
                new VehicleCategory { Id = 7, Name = "Truck" }
            );
        }
    }
}