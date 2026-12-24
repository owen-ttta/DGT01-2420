using InventoryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductAttachment> ProductAttachments => Set<ProductAttachment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(u => u.Username)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .IsRequired();

            entity.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(20);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(p => p.Price)
                .HasPrecision(12, 2);

            entity.HasOne(p => p.CreatedByUser)
                .WithMany(u => u.Products)
                .HasForeignKey(p => p.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ProductAttachment>(entity =>
        {
            entity.Property(a => a.OriginalName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(a => a.StorageKey)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(a => a.StorageKey)
                .IsUnique();

            entity.HasOne(a => a.Product)
                .WithMany(p => p.Attachments)
                .HasForeignKey(a => a.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.UploadedByUser)
                .WithMany(u => u.UploadedAttachments)
                .HasForeignKey(a => a.UploadedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
