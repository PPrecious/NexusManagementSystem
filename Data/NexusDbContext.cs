using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NexusManagementSystem.Models;
using System.Reflection.Emit;

namespace NexusManagementSystem.Data;

public class NexusDbContext(
    DbContextOptions<NexusDbContext> options)
    : IdentityDbContext<NexusUser>(options)
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Inspection> Inspections =>
        Set<Inspection>();

    public DbSet<PhotoRecord> Photos =>
        Set<PhotoRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Each product must have a unique SKU.
        builder.Entity<Product>()
            .HasIndex(p => p.SKU)
            .IsUnique();

        // Currency precision.
        builder.Entity<Product>()
            .Property(p => p.UnitPrice)
            .HasPrecision(18, 2);

        // Preserve inspections if a product is removed.
        builder.Entity<Inspection>()
            .HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}