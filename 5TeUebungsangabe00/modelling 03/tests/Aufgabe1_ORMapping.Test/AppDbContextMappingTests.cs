using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Test;

public class AppDbContextMappingTests
{
    [Fact]
    public void Sqlite_PreservesAddressesPortsBackendAndEnumCodes()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;

        using (var writeDb = new AppDbContext(options))
        {
            writeDb.Database.EnsureCreated();
            var server = new Server("web01", null, null, Distro.SUSE, null,
                new DateTime(2026, 1, 1), Stage.TEST, 4, 8, 100);
            server.Rack = new Rack("R-01", "Rack 1", 12);
            var localIp = new IP4Address([10, 0, 0, 1]);
            var webIp = new IP4Address([192, 168, 1, 10]);
            server.IpAddresses.AddRange([localIp, webIp]);

            var backend = new Application("Backend", localIp, false);
            var website = new Website("Website", webIp, "example.test", backend);
            var database = new Database("Database", localIp, Vendor.POSTGRESQL) { Application = backend };
            website.Ports.AddRange([new Port("80"), new Port("443")]);
            server.Services.AddRange([website, backend, database]);
            writeDb.Servers.Add(server);
            writeDb.SaveChanges();
        }

        using var readDb = new AppDbContext(options);
        var loadedServer = readDb.Servers.Single();
        Assert.Equal(new[] { "10.0.0.1", "192.168.1.10" },
            loadedServer.IpAddresses.Select(address => address.ToString()));
        var loadedWebsite = readDb.Websites.Include(website => website.Backend).Single();
        Assert.Equal("192.168.1.10", loadedWebsite.IpAddress.ToString());
        Assert.Equal(new[] { "80", "443" }, loadedWebsite.Ports.Select(port => port.Value));
        Assert.Equal("Backend", loadedWebsite.Backend?.Name);

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Distro, Stage, Vendor FROM Servers JOIN Services ON Servers.Id = Services.ServerID WHERE Vendor IS NOT NULL";
        using var reader = command.ExecuteReader();
        Assert.True(reader.Read());
        Assert.Equal("S", reader.GetString(0));
        Assert.Equal("T", reader.GetString(1));
        Assert.Equal("PG", reader.GetString(2));
    }
}
