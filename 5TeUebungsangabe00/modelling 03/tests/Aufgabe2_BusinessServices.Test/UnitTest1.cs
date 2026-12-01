using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.Services;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe2_BusinessServices.Test;

public class UnitTest1
{
    private AppDbContext GetEmptyContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:").Options;
        
        var db = new AppDbContext(options);
        
        db.Database.EnsureDeleted();
        db.Database.OpenConnection();
        db.Database.EnsureCreated();

        return db;
    }

    private void Seed(AppDbContext db)
    {
        var server1 = new Server(
            "Ayri",
            "big",
            "speng",
            Distro.RHE,
            "1te",
            new DateTime(2026,2,5),
            Stage.PRODUCTION,
            5,
            6,
            7);
        
        var server2 = new Server(
            "heisl",
            "smol",
            "speng",
            Distro.DEBIAN,
            "2te",
            new DateTime(2026,2,5),
            Stage.QUALITY,
            8,
            9,
            10);

        int[] ip01 = [1, 2, 3, 4]; 
        
        var ip1 = new IP4Address(ip01);
        
        int[] ip02 = [1, 2, 3, 4]; 
        
        var ip2 = new IP4Address(ip02);
        
        
        var service1 = new Service(
            "heisl", ip1);
        
        var service2 = new Service(
            "maus", ip2);
        
        var service3 = new Service(
            "heisl", ip1);

        var service4 = new Service(
            "maus", ip2);
        
        server1.Services.AddRange([service1, service3]);
        server2.Services.AddRange([service2, service4]);

        db.AddRange(server1, server2);
        
        db.SaveChanges();
        db.ChangeTracker.Clear();
    }
    
    
    [Fact]
    public void GetServersServiceTest()
    {
        // Arrange
        using var db = GetEmptyContext();
        Seed(db);

        var service = new ServerInfoService(db);

        // Act
        var result = service.GetServers();

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count);

        Assert.Contains(result, s => s.Name == "Ayri");
        Assert.Contains(result, s => s.Name == "heisl");
        
        var allServices = result.SelectMany(s => s.Services).ToList();

        Assert.Equal(4, allServices.Count);

        Assert.All(allServices, s =>
        {
            Assert.Equal("Service", s.Type);
            Assert.Equal("1.2.3.4", s.IpAddress);
            Assert.NotNull(s.Ports);
            Assert.Empty(s.Ports);
        });
    }
    
}
