using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;

namespace Aufgabe1_ORMapping.Test;

public sealed class Aufgabe1Test : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public Aufgabe1Test()
    {
        _connection.Open();
    }

    [Fact]
    public void PassengerCar_ReloadsVinLicensePlateAndInspection()
    {
        // Arrange
        using var db = CreateDatabase();
        var car = CreateCar(VehicleStatus.AVAILABLE, FuelType.PETROL, Transmission.MANUAL);
        car.Inspections.Add(new Inspection(new DateTime(2025, 6, 12), false, "Bremsen prüfen"));

        // Act
        db.Depots.Add(CreateDepot(car));
        db.SaveChanges();

        // AsNoTracking lädt eine neue Instanz aus SQLite.
        var savedCar = Assert.IsType<PassengerCar>(db.Vehicles.AsNoTracking().Single());

        // Assert
        Assert.Equal("WVWZZZ1JZXW000001", savedCar.Vin.Value);
        Assert.Equal("W-12345A", savedCar.LicensePlate.Value);
        Assert.Equal(5, savedCar.NumberOfSeats);
        Assert.Equal(12_000, savedCar.MileageInKm);

        var inspection = Assert.Single(savedCar.Inspections);
        Assert.Equal(new DateTime(2025, 6, 12), inspection.InspectionDate);
        Assert.False(inspection.Passed);
        Assert.Equal("Bremsen prüfen", inspection.InspectorNote);
    }

    [Fact]
    public void Depot_ReloadsAddressAndBothSidesOfVehicleRelationship()
    {
        // Arrange
        using var db = CreateDatabase();
        var van = new Transporter(
            new LicensePlate("W-98765B"),
            new Vin("WVWZZZ1JZXW000002"),
            "VW",
            "Transporter",
            new DateTime(2021, 3, 5),
            mileageInKm: 10_000,
            status: VehicleStatus.AVAILABLE,
            fuelType: FuelType.DIESEL,
            inspections: [],
            maxPayloadInKg: 1_200,
            hasTrailerHitch: true);

        // Act
        db.Depots.Add(CreateDepot(van));
        db.SaveChanges();
        db.ChangeTracker.Clear();

        var savedDepot = db.Depots
            .Include(depot => depot.Vehicles)
            .Single();
        var savedVan = Assert.IsType<Transporter>(Assert.Single(savedDepot.Vehicles));

        // Assert
        Assert.Equal(new Address("Spengergasse 20", "1050", "Wien"), savedDepot.Address);
        Assert.Equal(1_200, savedVan.MaxPayloadInKg);
        Assert.True(savedVan.HasTrailerHitch);

        Assert.Same(savedDepot, savedVan.Depot);
    }

    [Theory]
    [InlineData(VehicleStatus.AVAILABLE, FuelType.PETROL, Transmission.MANUAL, "A|PE|M")]
    [InlineData(VehicleStatus.IN_MAINTENANCE, FuelType.ELECTRIC, Transmission.AUTOMATIC, "M|EL|A")]
    public void PassengerCar_SavesEnumCodesAndReloadsEnums(
        VehicleStatus status,
        FuelType fuelType,
        Transmission transmission,
        string expectedCodes)
    {
        // Arrange
        using var db = CreateDatabase();
        var car = CreateCar(status, fuelType, transmission);

        // Act
        db.Depots.Add(CreateDepot(car));
        db.SaveChanges();

        // Direktes SQL zeigt die gespeicherten Codes vor der Rückwandlung in Enums.
        var codes = db.Database
            .SqlQueryRaw<string>(
                "SELECT Status || '|' || FuelType || '|' || Transmission AS Value FROM Vehicles")
            .Single();

        var savedEnums = db.PassengerCars
            .Select(car => new { car.Status, car.FuelType, car.Transmission })
            .Single();

        // Assert
        Assert.Equal(expectedCodes, codes);
        Assert.Equal(
            (status, fuelType, transmission),
            (savedEnums.Status, savedEnums.FuelType, savedEnums.Transmission));
    }

    public void Dispose() => _connection.Dispose();

    private AppDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    private static Depot CreateDepot(Vehicle vehicle)
    {
        var address = new Address("Spengergasse 20", "1050", "Wien");
        return new Depot("W01", "Wien", 20, true, address, [vehicle]);
    }

    private static PassengerCar CreateCar(
        VehicleStatus status,
        FuelType fuelType,
        Transmission transmission)
    {
        return new PassengerCar(
            new LicensePlate("W-12345A"),
            new Vin("WVWZZZ1JZXW000001"),
            "VW",
            "Golf",
            new DateTime(2020, 4, 3),
            mileageInKm: 12_000,
            status: status,
            fuelType: fuelType,
            inspections: [],
            numberOfSeats: 5,
            transmission: transmission);
    }
}
