using DotnetMvcFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetMvcFirst.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Admin> Admins => Set<Admin>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Name).HasMaxLength(120).IsRequired();
            entity.Property(product => product.Price).HasPrecision(18, 2);
            entity.Property(product => product.CreatedAtUtc).HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("admins");
            entity.HasKey(admin => admin.Id);
            entity.Property(admin => admin.Username).HasMaxLength(64).IsRequired();
            entity.HasIndex(admin => admin.Username).IsUnique();
            entity.Property(admin => admin.PasswordHash).IsRequired();
            entity.Property(admin => admin.CreatedAtUtc).HasDefaultValueSql("NOW()");
        });
    }
}
