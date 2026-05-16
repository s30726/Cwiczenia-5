using ComputerManagerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerManagerAPI.Data.Seed;

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        // =========================
        // Component Types
        // =========================
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType
            {
                Id = 1,
                Abbreviation = "CPU",
                Name = "Processor"
            },
            new ComponentType
            {
                Id = 2,
                Abbreviation = "GPU",
                Name = "Graphics Card"
            },
            new ComponentType
            {
                Id = 3,
                Abbreviation = "RAM",
                Name = "Memory"
            }
        );

        // =========================
        // Manufacturers
        // =========================
        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "INTEL",
                Name = "Intel Corporation",
                FoundationDate = new DateTime(1968, 7, 18)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "NVIDIA",
                Name = "NVIDIA Corporation",
                FoundationDate = new DateTime(1993, 4, 5)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "KING",
                Name = "Kingston",
                FoundationDate = new DateTime(1987, 10, 17)
            }
        );

        // =========================
        // Components
        // =========================
        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Id = 1,
                Code = "I9-14900K",
                Name = "Intel Core i9-14900K",
                Description = "High-end gaming processor",
                ComponentManufacturerId = 1,
                ComponentTypeId = 1
            },
            new Component
            {
                Id = 2,
                Code = "RTX4090",
                Name = "NVIDIA RTX 4090",
                Description = "High performance graphics card",
                ComponentManufacturerId = 2,
                ComponentTypeId = 2
            },
            new Component
            {
                Id = 3,
                Code = "DDR5-32GB",
                Name = "Kingston Fury 32GB DDR5",
                Description = "DDR5 RAM memory",
                ComponentManufacturerId = 3,
                ComponentTypeId = 3
            }
        );

        // =========================
        // PCs
        // =========================
        modelBuilder.Entity<Pc>().HasData(
            new Pc
            {
                Id = 1,
                Name = "Gaming Beast X",
                Weight = 12.5m,
                Warranty = 36,
                CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0),
                Stock = 5
            },
            new Pc
            {
                Id = 2,
                Name = "Office Mini Pro",
                Weight = 4.2m,
                Warranty = 24,
                CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0),
                Stock = 12
            },
            new Pc
            {
                Id = 3,
                Name = "Developer Station",
                Weight = 8.8m,
                Warranty = 48,
                CreatedAt = new DateTime(2026, 3, 10, 11, 15, 0),
                Stock = 3
            }
        );

        // =========================
        // PC Components
        // =========================
        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent
            {
                PcId = 1,
                ComponentId = 1,
                Amount = 1
            },
            new PcComponent
            {
                PcId = 1,
                ComponentId = 2,
                Amount = 1
            },
            new PcComponent
            {
                PcId = 1,
                ComponentId = 3,
                Amount = 2
            },
            new PcComponent
            {
                PcId = 2,
                ComponentId = 3,
                Amount = 1
            },
            new PcComponent
            {
                PcId = 3,
                ComponentId = 1,
                Amount = 1
            }
        );
    }
}