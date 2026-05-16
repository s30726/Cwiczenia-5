using ComputerManagerAPI.Data.Seed;
using ComputerManagerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerManagerAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Pc> Pcs { get; set; }

    public DbSet<Component> Components { get; set; }

    public DbSet<ComponentType> ComponentTypes { get; set; }

    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

    public DbSet<PcComponent> PcComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // Pc
        // =========================

        modelBuilder.Entity<Pc>()
            .Property(p => p.Weight)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Pc>()
            .Property(p => p.Name)
            .HasMaxLength(150);

        // =========================
        // Component
        // =========================

        modelBuilder.Entity<Component>()
            .Property(c => c.Code)
            .HasMaxLength(30);

        modelBuilder.Entity<Component>()
            .Property(c => c.Name)
            .HasMaxLength(100);

        modelBuilder.Entity<Component>()
            .Property(c => c.Description)
            .HasMaxLength(300);

        // =========================
        // ComponentType
        // =========================

        modelBuilder.Entity<ComponentType>()
            .Property(ct => ct.Abbreviation)
            .HasMaxLength(30);

        modelBuilder.Entity<ComponentType>()
            .Property(ct => ct.Name)
            .HasMaxLength(150);

        // =========================
        // ComponentManufacturer
        // =========================

        modelBuilder.Entity<ComponentManufacturer>()
            .Property(cm => cm.Abbreviation)
            .HasMaxLength(30);

        modelBuilder.Entity<ComponentManufacturer>()
            .Property(cm => cm.Name)
            .HasMaxLength(100);

        // =========================
        // Composite Key
        // =========================

        modelBuilder.Entity<PcComponent>()
            .HasKey(pc => new
            {
                pc.PcId,
                pc.ComponentId
            });

        // =========================
        // Pc -> PcComponent
        // =========================

        modelBuilder.Entity<PcComponent>()
            .HasOne(pc => pc.Pc)
            .WithMany(p => p.PcComponents)
            .HasForeignKey(pc => pc.PcId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // Component -> PcComponent
        // =========================

        modelBuilder.Entity<PcComponent>()
            .HasOne(pc => pc.Component)
            .WithMany(c => c.PcComponents)
            .HasForeignKey(pc => pc.ComponentId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // Component -> ComponentType
        // =========================

        modelBuilder.Entity<Component>()
            .HasOne(c => c.ComponentType)
            .WithMany(ct => ct.Components)
            .HasForeignKey(c => c.ComponentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // Component -> Manufacturer
        // =========================

        modelBuilder.Entity<Component>()
            .HasOne(c => c.ComponentManufacturer)
            .WithMany(cm => cm.Components)
            .HasForeignKey(c => c.ComponentManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // Seed Data
        // =========================

        SeedData.Seed(modelBuilder);
    }
}