using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Test;

[CollectionDefinition("Sequential")]
public class SequentialCollection {
    // Intentionally empty. Using a fixture type is optional here.
    // The presence of this definition allows using [Collection("Sequential")] on test classes.
}

// Tests within the same collection never run in parallel!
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
            new TrackingCode("PKG00002222"),
            new WeightGram(500),
            ShipmentStatus.Delivered,
            ShippingMethod.Standard,
            new Address("ayri", "timi"),
            true);
        
        var parcel2 = new Parcel(
            new TrackingCode("PKG00003333"),
            new WeightGram(5500),
            ShipmentStatus.Cancelled,
            ShippingMethod.Economy,
            new Address("heisl", "bowling"),
            true);
        
        parcel1.Scans.Add(new ScanEntry(DateTime.Now, "Wien"));
        parcel1.Scans.Add(new ScanEntry(DateTime.Now, "Graz"));

        var dokument = new Document(new TrackingCode("PKG00005555"),
            new WeightGram(200),
            ShipmentStatus.Delivered,
            ShippingMethod.Express,
            new Address("bum", "timi"),
        20);
        
        db.AddRange(parcel1,parcel2 ,dokument);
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
        using var db = GetEmptyDbContext();
        Seed(db);
        
        var result = db.GetShipmentsByShipmentStatus(ShipmentStatus.Delivered);
        
        Assert.NotNull(result);
        
        Assert.Contains(result, x => x.Status == ShipmentStatus.Delivered);
        
        Assert.DoesNotContain(result, x => x.Status == ShipmentStatus.Cancelled);
        
        Assert.True(result.Count == 2);
    }
    
    [Fact]
    public void GetParcelsByCityTest()
    {
        using var db = GetEmptyDbContext();
        Seed(db);

        var result = db.GetShipmentsByCity("timi");
        
        Assert.NotNull(result);
        
        Assert.Contains(result, x => x.Address.City == "timi");
        
        Assert.DoesNotContain(result, x => x.Address.City == "bowling");
        
        Assert.True(result.Count == 1);
    }
}
