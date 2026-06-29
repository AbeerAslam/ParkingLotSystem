using Microsoft.EntityFrameworkCore;
using ParkingLotSystem.Models;

namespace ParkingLotSystem.Database;

public class AppDbContext : DbContext
{
    public DbSet<ParkingLot> ParkingLots { get; set; }
    public DbSet<Floor> Floors { get; set; }
    public DbSet<ParkingSpot> ParkingSpots { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<ParkingTicket> ParkingTickets { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>()
            .HasDiscriminator<string>("VehicleType")
            .HasValue<Motorcycle>("Motorcycle")
            .HasValue<Car>("Car")
            .HasValue<Truck>("Truck");

        modelBuilder.Entity<ParkingSpot>()
            .HasDiscriminator<string>("SpotType")
            .HasValue<CompactSpot>("Compact")
            .HasValue<LargeSpot>("Large")
            .HasValue<HandicappedSpot>("Handicapped");

        modelBuilder.Entity<ParkingLot>().HasData(
            new ParkingLot { Id = 1, Name = "Main Parking Lot" }
        );

        modelBuilder.Entity<Floor>().HasData(
            new Floor { Id = 1, FloorNumber = 1, ParkingLotId = 1 },
            new Floor { Id = 2, FloorNumber = 2, ParkingLotId = 1 }
        );

        modelBuilder.Entity<CompactSpot>().HasData(
            new { Id = 1, SpotNumber = 101, IsOccupied = false, FloorId = 1 },
            new { Id = 2, SpotNumber = 102, IsOccupied = false, FloorId = 1 },
            new { Id = 3, SpotNumber = 201, IsOccupied = false, FloorId = 2 }
        );

        modelBuilder.Entity<LargeSpot>().HasData(
            new { Id = 4, SpotNumber = 103, IsOccupied = false, FloorId = 1 },
            new { Id = 5, SpotNumber = 202, IsOccupied = false, FloorId = 2 }
        );

        modelBuilder.Entity<HandicappedSpot>().HasData(
            new { Id = 6, SpotNumber = 104, IsOccupied = false, FloorId = 1 }
        );
    }
}