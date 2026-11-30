using Aufgabe2_BusinessServices.Services;

namespace Aufgabe1_ORMapping.Test;
using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ServerQueryTesting
{
    [Fact]
    public void GetServersByDistro()
    {
        using var db = new SqliteConnection("Data Source=:memory:");
        db.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(db).Options;

        using var writeDb = new AppDbContext(options);
        writeDb.Database.EnsureCreated();

        var rack = new Rack("R-01", "Testrack", 12);
        var date = new DateTime(2026, 1, 1);

        var web01 = new Server("web01", null, null, Distro.SUSE, null,
            date, Stage.TEST, 4, 8, 100);
        var mail01 = new Server("mail01", null, null, Distro.DEBIAN, null,
            date, Stage.TEST, 4, 8, 100);
        var web02 = new Server("web02", null, null, Distro.SUSE, null,
            date, Stage.TEST, 4, 8, 100);

        rack.Servers.AddRange([web01, mail01, web02]);
        writeDb.Racks.Add(rack);
        writeDb.SaveChanges();
    

        using var readDb =  new AppDbContext(options);
        var result = readDb.GetServersByDistro(Distro.SUSE);
        
        var names = result.Select(s => s.Name).OrderBy(name => name).ToList();
        Assert.Equal(new[] {"web01", "web02"}, names);
    }

    [Fact]
public void GetServersByDatabaseVendor()
{
    // Arrange: SQLite-Testdatenbank öffnen.
    using var connection = new SqliteConnection("Data Source=:memory:");
    connection.Open();

    var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlite(connection)
        .Options;

    using (var writeDb = new AppDbContext(options))
    {
        writeDb.Database.EnsureCreated();

        var rack = new Rack("R-01", "Testrack", 12);
        var date = new DateTime(2026, 1, 1);

        var web01 = new Server("web01", null, null, Distro.SUSE, null,
            date, Stage.TEST, 4, 8, 100);

        var mail01 = new Server("mail01", null, null, Distro.DEBIAN, null,
            date, Stage.TEST, 4, 8, 100);

        // Auf web01 laufen zwei PostgreSQL-Datenbanken.
        var webIp = new IP4Address([10, 0, 0, 1]);
        var shop = new Application("Shop", webIp, false);
        var orders = new Database("Orders", webIp, Vendor.POSTGRESQL) { Application = shop };
        var archive = new Database("Archive", webIp, Vendor.POSTGRESQL) { Application = shop };
        web01.Services.AddRange([shop, orders, archive]);

        // Auf mail01 läuft eine MySQL-Datenbank.
        var mailIp = new IP4Address([10, 0, 0, 2]);
        var mail = new Application("Mail", mailIp, false);
        var inbox = new Database("Inbox", mailIp, Vendor.MYSQL) { Application = mail };
        mail01.Services.AddRange([mail, inbox]);

        rack.Servers.AddRange([web01, mail01]);
        writeDb.Racks.Add(rack);
        writeDb.SaveChanges();
    }

    // Act: Mit einem frischen Context nach beiden Herstellern suchen.
    using var readDb = new AppDbContext(options);
    var postgresServers = readDb.GetServersByDatabaseVendor(Vendor.POSTGRESQL);
    var mysqlServers = readDb.GetServersByDatabaseVendor(Vendor.MYSQL);

    // Assert: Für jeden Hersteller muss genau der passende Server zurückkommen.
    Assert.Equal("web01", Assert.Single(postgresServers).Name);
    Assert.Equal("mail01", Assert.Single(mysqlServers).Name);
}  

    [Fact]
    public void GetServerInfos_ReturnsWebsiteWithAddressAndNumericPorts()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        using (var writeDb = new AppDbContext(options))
        {
            writeDb.Database.EnsureCreated();

            var rack = new Rack("R-01", "Testrack", 12);
            var server = new Server("web01", null, null, Distro.SUSE, null,
                new DateTime(2026, 1, 1), Stage.TEST, 4, 8, 100);

            var address = new IP4Address([192, 168, 1, 10]);
            var website = new Website("Schulwebsite", address, "schule.test");
            website.Ports.AddRange([new Port("80"), new Port("443")]);

            server.Services.Add(website);
            rack.Servers.Add(server);

            writeDb.Racks.Add(rack);
            writeDb.SaveChanges();
        }

        // Act
        using var readDb = new AppDbContext(options);
        var service = new ServerInfoService(readDb);
        var result = service.GetServers();

        // Assert
        var serverInfo = Assert.Single(result);
        Assert.Equal("web01", serverInfo.Name);

        var serviceInfo = Assert.Single(serverInfo.Services);
        Assert.Equal("Schulwebsite", serviceInfo.Name);
        Assert.Equal("Website", serviceInfo.Type);
        Assert.Equal("192.168.1.10", serviceInfo.IpAddress);
        Assert.Equal(new[] { 80, 443 }, serviceInfo.Ports);
    }

    [Fact]
    public void GetServerCountsByDistro_CountsServersPerDistribution()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;

        using (var writeDb = new AppDbContext(options))
        {
            writeDb.Database.EnsureCreated();
            var rack = new Rack("R-01", "Testrack", 12);
            var date = new DateTime(2026, 1, 1);
            rack.Servers.Add(new Server("web01", null, null, Distro.SUSE, null,
                date, Stage.TEST, 4, 8, 100));
            rack.Servers.Add(new Server("mail01", null, null, Distro.DEBIAN, null,
                date, Stage.TEST, 4, 8, 100));
            rack.Servers.Add(new Server("web02", null, null, Distro.SUSE, null,
                date, Stage.TEST, 4, 8, 100));
            writeDb.Racks.Add(rack);
            writeDb.SaveChanges();
        }

        using var readDb = new AppDbContext(options);
        var result = readDb.GetServerCountsByDistro();

        Assert.Equal(new[] { "DEBIAN: 1", "SUSE: 2" }, result.OrderBy(entry => entry));
    }
}
