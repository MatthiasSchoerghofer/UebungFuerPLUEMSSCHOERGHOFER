using Aufgabe1_ORMapping.Model;
using Bogus;
using Bogus.DataSets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Aufgabe1_ORMapping.Infrastructure;


public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Todo: only for demonstration, should be replaced!
    //public DbSet<Model.Person> People => Set<Model.Person>();

    public DbSet<Shipment> Shipments => Set<Shipment>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.Entity<Person>()...

        modelBuilder.Entity<Shipment>().Property(s => s.Method)
            .HasConversion(EnumCodes(
                (ShippingMethod.Standard, "STD"),
                (ShippingMethod.Express, "EXP"), 
                (ShippingMethod.Economy, "ECO")));

        modelBuilder.Entity<Shipment>().Property(s => s.Status)
            .HasConversion(EnumCodes(
                (ShipmentStatus.Pending, "P"),
                (ShipmentStatus.Delivered, "D"),
                (ShipmentStatus.Cancelled, "C")
                ));

        modelBuilder.Entity<Shipment>().OwnsMany(s => s.Scans, scan =>
        {
            scan.ToTable("ScanEntries");
            scan.Property<int>("Id").ValueGeneratedOnAdd();
            scan.HasKey("Id");
        });

        modelBuilder.Entity<Shipment>().HasDiscriminator<string>("ShipmentType")
            .HasValue<Parcel>("P")
            .HasValue<Document>("D");

        modelBuilder.Entity<Shipment>().Property(s => s.TrackingCode)
            .HasConversion(v => v.Value, v => new TrackingCode(v));

        modelBuilder.Entity<Shipment>().Property(s => s.Weight)
            .HasConversion(v => v.Value, v => new WeightGram(v));
        
        base.OnModelCreating(modelBuilder);
    }

    private static ValueConverter<TEnum, TCode> EnumCodes<TEnum, TCode>(
        params (TEnum Value, TCode Code)[] pairs)
        where TEnum : struct, Enum
        where TCode : notnull
    {
        var codes = pairs
            .ToDictionary(p => p.Value, 
                p => p.Code);
        
        var values = pairs
            .ToDictionary(p => p.Code, 
                p => p.Value);

        return new ValueConverter<TEnum, TCode>(
            value => codes[value], 
            code => values[code]);
    }
    //Eine Abfrage, welche alle Sendungen anhand eines übergebenen ShipmentStatus liefert.
    public List<Shipment> GetShipmentsByShipmentStatus(ShipmentStatus shipmentStatus)
    {
        return Shipments.Where(s => s.Status == shipmentStatus).ToList();
    }
    
    //Eine Abfrage, welche alle Pakete (Parcel) anhand einer übergebenen Stadt (City) liefert.
    //Die zugehörigen ScanEntries sind mitzuladen.

    public List<Parcel> GetShipmentsByCity(string city)
    {
        return Shipments.OfType<Parcel>()
            .Where(p => p.Address.City == city)
            .Include(p => p.Scans )
            .ToList();
    }

}