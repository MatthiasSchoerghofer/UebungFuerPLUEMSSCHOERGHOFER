using Aufgabe1_ORMapping.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Aufgabe1_ORMapping.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Depot> Depots => Set<Depot>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<PassengerCar> PassengerCars => Set<PassengerCar>();
    public DbSet<Transporter> Transporters => Set<Transporter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var vehicles = modelBuilder.Entity<Vehicle>();

        vehicles.Property(v => v.Vin)
            .HasConversion(v => v.Value, value => new Vin(value));

        vehicles.Property(v => v.LicensePlate)
            .HasConversion(p => p.Value, value => new LicensePlate(value));

        vehicles.Property(v => v.Status)
            .HasConversion(EnumCodes(
                (VehicleStatus.AVAILABLE, 'A'),
                (VehicleStatus.RENTED, 'R'),
                (VehicleStatus.IN_MAINTENANCE, 'M'),
                (VehicleStatus.RETIRED, 'X')));

        vehicles.Property(v => v.FuelType)
            .HasConversion(EnumCodes(
                (FuelType.PETROL, "PE"),
                (FuelType.DIESEL, "DI"),
                (FuelType.ELECTRIC, "EL"),
                (FuelType.HYBRID, "HY")));

        modelBuilder.Entity<PassengerCar>()
            .Property(c => c.Transmission)
            .HasConversion(EnumCodes(
                (Transmission.MANUAL, 'M'),
                (Transmission.AUTOMATIC, 'A')));

        vehicles.OwnsMany(v => v.Inspections, inspections =>
            inspections.Property(i => i.Passed)
                .HasDefaultValue(true));

        modelBuilder.Entity<Depot>()
            .Property(d => d.Covered)
            .HasDefaultValue(true);

        // SQLite does not enforce RangeAttribute on INSERT or UPDATE.
        modelBuilder.Entity<Depot>()
            .ToTable(t => t.HasCheckConstraint("CK_Depot_Capacity", "Capacity > 0"));

        vehicles.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Vehicle_Mileage", "MileageInKm >= 0");
            t.HasCheckConstraint("CK_PassengerCar_Seats", "NumberOfSeats > 0");
            t.HasCheckConstraint("CK_Transporter_Payload", "MaxPayloadInKg > 0");
        });
    }

    private static ValueConverter<TEnum, TCode> EnumCodes<TEnum, TCode>(
        params (TEnum Value, TCode Code)[] pairs)
        where TEnum : struct, Enum
        where TCode : notnull
    {
        var codes = pairs.ToDictionary(p => p.Value, p => p.Code);
        var values = pairs.ToDictionary(p => p.Code, p => p.Value);

        return new ValueConverter<TEnum, TCode>(value => codes[value], code => values[code]);
    }
}
