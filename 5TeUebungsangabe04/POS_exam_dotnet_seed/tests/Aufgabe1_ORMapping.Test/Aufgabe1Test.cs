using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Test;

[CollectionDefinition("Sequential")]
public class SequentialCollection
{
}

[Collection("Sequential")]
public class Aufgabe1Test
{
    private readonly ITestOutputHelper output;

    public Aufgabe1Test(ITestOutputHelper output)
    {
        this.output = output;
    }

    private AppDbContext GetEmptyDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(@"Data Source=app.db")
            .LogTo(output.WriteLine)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors()
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        return db;
    }

    private void Seed(AppDbContext db)
    {
        var parcel1 = new Parcel(
            new TrackingCode("PKG00000001"),
            new WeightGram(500),
            ShipmentStatus.Delivered,
            ShippingMethod.Express,
            new Address("Hauptstraße 1", "Wien"),
            true
        );

        parcel1.Scans.Add(new ScanEntry(DateTime.Now, "Wien"));
        parcel1.Scans.Add(new ScanEntry(DateTime.Now, "Graz"));

        var parcel2 = new Parcel(
            new TrackingCode("PKG00000002"),
            new WeightGram(1000),
            ShipmentStatus.Pending,
            ShippingMethod.Standard,
            new Address("Hauptstraße 2", "Graz"),
            false
        );

        var document = new Document(
            new TrackingCode("PKG00000003"),
            new WeightGram(100),
            ShipmentStatus.Delivered,
            ShippingMethod.Economy,
            new Address("Hauptstraße 3", "Wien"),
            5
        );

        db.Shipments.AddRange(parcel1, parcel2, document);
        db.SaveChanges();
        db.ChangeTracker.Clear();
    }

    [Fact]
    public void CreateDatabaseTest()
    {
        using var db = GetEmptyDbContext();
    }

    [Fact]
    public void GetShipmentsByStatusTest()
    {
        // Arrange
        using var db = GetEmptyDbContext();
        Seed(db);

        // Act
        var result = db.GetShipmentsByStatus(
            ShipmentStatus.Delivered);

        // Assert
        Assert.Equal(2, result.Count);

        Assert.All(result, s =>
            Assert.Equal(ShipmentStatus.Delivered, s.Status));

        var parcel = Assert.Single(result.OfType<Parcel>());
        var document = Assert.Single(result.OfType<Document>());

        Assert.Equal("PKG00000001", parcel.TrackingCode.Value);
        Assert.Equal("PKG00000003", document.TrackingCode.Value);

        Assert.Equal(500, parcel.Weight.Value);
        Assert.Equal(100, document.Weight.Value);

        Assert.Equal(ShippingMethod.Express, parcel.Method);
        Assert.Equal(ShippingMethod.Economy, document.Method);

        Assert.True(parcel.IsFragile);
        Assert.Equal(5, document.Pages);
    }

    [Fact]
    public void GetParcelsByCityTest()
    {
        // Arrange
        using var db = GetEmptyDbContext();
        Seed(db);

        // Act
        var result = db.GetParcelsByCity("Wien");

        // Assert
        Assert.Single(result);

        var parcel = result[0];

        Assert.True(parcel.Id > 0);
        Assert.Equal("PKG00000001", parcel.TrackingCode.Value);
        Assert.Equal(500, parcel.Weight.Value);

        Assert.Equal("Wien", parcel.Address.City);
        Assert.Equal("Hauptstraße 1", parcel.Address.Street);

        Assert.Equal(2, parcel.Scans.Count);

        Assert.Contains(parcel.Scans, s => s.Location == "Wien");
        Assert.Contains(parcel.Scans, s => s.Location == "Graz");
    }
}