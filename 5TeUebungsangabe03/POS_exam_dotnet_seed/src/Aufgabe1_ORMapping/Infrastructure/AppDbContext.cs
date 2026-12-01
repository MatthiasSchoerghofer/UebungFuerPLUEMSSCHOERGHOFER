using Aufgabe1_ORMapping.Model;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Depot> Depots => Set<Depot>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<PassengerCar> PassengerCars => Set<PassengerCar>();
    public DbSet<Transporter> Transporters => Set<Transporter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Rich Type: VIN
        modelBuilder.Entity<Vehicle>()
            .Property(v => v.Vin)
            .HasConversion(
                v => v.ToString(),
                v => new Vin(v))
            .IsRequired();

        // Rich Type: LicensePlate
        modelBuilder.Entity<Vehicle>()
            .Property(v => v.LicensePlate)
            .HasConversion(
                v => v.ToString(),
                v => new LicensePlate(v))
            .IsRequired();

        // Enum: VehicleStatus
        modelBuilder.Entity<Vehicle>()
            .Property(v => v.Status)
            .HasConversion(
                v => v == VehicleStatus.AVAILABLE ? 'A' :
                     v == VehicleStatus.RENTED ? 'R' :
                     v == VehicleStatus.IN_MAINTENANCE ? 'M' : 'X',

                v => v == 'A' ? VehicleStatus.AVAILABLE :
                     v == 'R' ? VehicleStatus.RENTED :
                     v == 'M' ? VehicleStatus.IN_MAINTENANCE :
                                VehicleStatus.RETIRED);

        // Enum: FuelType
        modelBuilder.Entity<Vehicle>()
            .Property(v => v.FuelType)
            .HasConversion(
                v => v == FuelType.PETROL ? "PE" :
                     v == FuelType.DIESEL ? "DI" :
                     v == FuelType.ELECTRIC ? "EL" : "HY",

                v => v == "PE" ? FuelType.PETROL :
                     v == "DI" ? FuelType.DIESEL :
                     v == "EL" ? FuelType.ELECTRIC :
                                 FuelType.HYBRID);

        // Enum: Transmission
        modelBuilder.Entity<PassengerCar>()
            .Property(v => v.Transmission)
            .HasConversion(
                v => v == Transmission.MANUAL ? 'M' : 'A',
                v => v == 'M' ? Transmission.MANUAL :
                                Transmission.AUTOMATIC);
    }
}