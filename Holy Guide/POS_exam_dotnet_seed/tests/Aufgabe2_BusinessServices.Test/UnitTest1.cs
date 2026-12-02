using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe2_BusinessServices.Test;

public class UnitTest1
{
    private AppDbContext GetEmptyDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        var db = new AppDbContext(options);

        db.Database.OpenConnection();
        db.Database.EnsureCreated();

        return db;
    }
    
    private void Seed(AppDbContext db)
    {
        var parcel1 = new Parcel(
            new TrackingCode("PKG00000003"),
            new WeightGram(500),
            ShipmentStatus.Delivered,
            ShippingMethod.Express,
            new Address("Hauptstraße 1", "Wien"),
            true
        );

        parcel1.Scans.Add(new ScanEntry(DateTime.Now, "Wien"));
        parcel1.Scans.Add(new ScanEntry(DateTime.Now, "Graz"));

        var parcel2 = new Parcel(
            new TrackingCode("PKG00000001"),
            new WeightGram(1000),
            ShipmentStatus.Delivered,
            ShippingMethod.Standard,
            new Address("Hauptstraße 2", "Graz"),
            false
        );

        var parcel3 = new Parcel(
            new TrackingCode("PKG00000002"),
            new WeightGram(250),
            ShipmentStatus.Pending,
            ShippingMethod.Standard,
            new Address("Hauptstraße 3", "Linz"),
            false
        );

        var document = new Document(
            new TrackingCode("PKG00000004"),
            new WeightGram(100),
            ShipmentStatus.Delivered,
            ShippingMethod.Economy,
            new Address("Hauptstraße 4", "Wien"),
            5
        );

        db.Shipments.AddRange(
            parcel1, parcel2, parcel3, document);

        db.SaveChanges();
        db.ChangeTracker.Clear();
    }
}
