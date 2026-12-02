using IslandDrive.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IslandDrive.Web.Data;

public sealed class IslandDriveContext(DbContextOptions<IslandDriveContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Booking>().HasOne(b => b.Customer).WithMany()
            .HasForeignKey(b => b.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Booking>().HasOne(b => b.CheckoutAgent).WithMany()
            .HasForeignKey(b => b.CheckoutAgentId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Booking>().HasOne(b => b.CheckinAgent).WithMany()
            .HasForeignKey(b => b.CheckinAgentId).OnDelete(DeleteBehavior.Restrict);
    }
}
