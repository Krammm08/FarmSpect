using FarmSpect.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FarmSpect.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Crop> Crops => Set<Crop>();
    public DbSet<PriceLog> PriceLogs => Set<PriceLog>();
    public DbSet<HarvestListing> HarvestListings => Set<HarvestListing>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // ALWAYS keep this first line!

        // Enforce unique mobile number (Function 3 failure case)
        builder.Entity<ApplicationUser>()
            .HasIndex(u => u.MobileNumber)
            .IsUnique();

        // Prevent SQL Server "multiple cascade paths" error on Order (Buyer + Producer)
        builder.Entity<Order>()
            .HasOne(o => o.Buyer)
            .WithMany()
            .HasForeignKey(o => o.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(o => o.Producer)
            .WithMany()
            .HasForeignKey(o => o.ProducerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<OrderItem>()
            .HasOne(oi => oi.HarvestListing)
            .WithMany()
            .HasForeignKey(oi => oi.HarvestListingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}