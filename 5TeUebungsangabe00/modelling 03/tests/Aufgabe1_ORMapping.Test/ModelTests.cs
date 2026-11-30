using Aufgabe1_ORMapping.Model;

namespace Aufgabe1_ORMapping.Test;

public class ModelTests
{
    private static IP4Address CreateAddress() => new(new[] { 192, 168, 1, 10 });

    private static Server CreateServer(
        int cores = 4, int memory = 16, int disk = 512,
        Distro distro = Distro.DEBIAN, Stage stage = Stage.TEST) =>
        new("server-01", null, null, distro, null, new DateTime(2026, 1, 1),
            stage, cores, memory, disk);

    [Fact]
    public void Rack_Defaults_AllowAnEmptyRackWithUnknownOptionalValues()
    {
        var rack = new Rack("R01", "Hauptraum", 42);

        Assert.True(rack.Lockable);
        Assert.Null(rack.UplinkInMBit);
        Assert.Null(rack.PowerSupplyInWatt);
        Assert.Empty(rack.Servers);
    }

    [Fact]
    public void Rack_ExplicitValues_PreserveFalseAndZero()
    {
        var rack = new Rack("R01", "Hauptraum", 0, false, 0, 0);

        Assert.False(rack.Lockable);
        Assert.Equal(0, rack.NumberOfSlots);
        Assert.Equal(0, rack.UplinkInMBit);
        Assert.Equal(0, rack.PowerSupplyInWatt);
    }

    [Fact]
    public void Rack_NullRequiredText_IsRejected()
    {
        Assert.ThrowsAny<ArgumentException>(() => new Rack(null!, "Name", 1));
        Assert.ThrowsAny<ArgumentException>(() => new Rack("Key", null!, 1));
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(-1, 1, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(1, -1, 1)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 1, -1)]
    public void Server_NonPositiveResources_AreRejected(int cores, int memory, int disk)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateServer(cores, memory, disk));
    }

    [Fact]
    public void Server_MinimumPositiveResources_AreAccepted()
    {
        var server = CreateServer(1, 1, 1);

        Assert.Equal(1, server.NumberOfCores);
        Assert.Equal(1, server.MemoryInGB);
        Assert.Equal(1, server.DiskSpaceInGB);
        Assert.Equal(new DateTime(2026, 1, 1), server.LastUpdated);
        Assert.Null(server.Type);
        Assert.Null(server.Manufacturer);
        Assert.Null(server.Version);
        Assert.Empty(server.IpAddresses);
        Assert.Empty(server.Services);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Server_MissingName_IsRejected(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Server(name!, null, null, Distro.RHE, null, new DateTime(2026, 1, 1),
                Stage.PRODUCTION, 1, 1, 1));
    }

    [Fact]
    public void Server_UndefinedEnums_AreRejected()
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateServer(distro: (Distro)999));
        Assert.ThrowsAny<ArgumentException>(() => CreateServer(stage: (Stage)999));
    }

    [Theory]
    [InlineData("1")]
    [InlineData("65535")]
    [InlineData("443")]
    public void Port_ValidRange_PreservesValue(string value)
    {
        var port = new Port(value);

        Assert.Equal(value, port.Value);
        Assert.Equal(value, port.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("65536")]
    [InlineData("999999999999999999")]
    public void Port_InvalidValue_IsRejected(string? value)
    {
        Assert.ThrowsAny<ArgumentException>(() => new Port(value!));
    }

    [Fact]
    public void Ip4Address_OctetBounds_AreAccepted()
    {
        var address = new IP4Address(new[] { 0, 255, 0, 255 });

        Assert.Equal(new[] { 0, 255, 0, 255 }, address.Value);
        Assert.Equal("0.255.0.255", address.ToString());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(5)]
    public void Ip4Address_WrongOctetCount_IsRejected(int count)
    {
        Assert.ThrowsAny<ArgumentException>(() => new IP4Address(new int[count]));
    }

    [Theory]
    [InlineData(0, -1)]
    [InlineData(1, 256)]
    [InlineData(2, -1)]
    [InlineData(3, 256)]
    public void Ip4Address_OutOfRangeOctet_IsRejected(int index, int value)
    {
        var octets = new[] { 192, 168, 1, 10 };
        octets[index] = value;

        Assert.ThrowsAny<ArgumentException>(() => new IP4Address(octets));
    }

    [Fact]
    public void Ip4Address_NullArray_IsRejected()
    {
        Assert.ThrowsAny<ArgumentException>(() => new IP4Address(null!));
    }

    [Fact]
    public void Ip4Address_ArrayMutation_CannotInvalidateAddress()
    {
        var input = new[] { 192, 168, 1, 10 };
        var address = new IP4Address(input);

        input[0] = -1;
        var output = address.Value;
        output[1] = 256;

        Assert.Equal(new[] { 192, 168, 1, 10 }, address.Value);
    }

    [Fact]
    public void Schema_DefaultAndEquality_AreBasedOnValues()
    {
        var schema = new Schema("public");

        Assert.False(schema.ReadOnly);
        Assert.Equal(schema, new Schema("public", false));
        Assert.NotEqual(schema, new Schema("public", true));
        Assert.NotEqual(schema, new Schema("other", false));
        Assert.ThrowsAny<ArgumentException>(() => new Schema(null!));
    }

    [Fact]
    public void Service_RequiredValues_AreCheckedAndPortsStartEmpty()
    {
        var address = CreateAddress();
        var service = new Service("SSH", address);

        Assert.Equal("SSH", service.Name);
        Assert.Same(address, service.IpAddress);
        Assert.Empty(service.Ports);
        Assert.ThrowsAny<ArgumentException>(() => new Service(null!, address));
        Assert.ThrowsAny<ArgumentException>(() => new Service("SSH", null!));
    }

    [Fact]
    public void SpecializedServices_InheritCommonValues()
    {
        var address = CreateAddress();
        var app = new Application("API", address, true);
        var website = new Website("Web", address, "example.org", app);
        var database = new Database("DB", address, Vendor.POSTGRESQL);

        Service[] services = { website, app, database };
        Assert.All(services, service => Assert.Same(address, service.IpAddress));
        Assert.Equal("Web", website.Name);
        Assert.Equal("example.org", website.Domain);
        Assert.Same(app, website.Backend);
        Assert.True(app.Public);
        Assert.Equal(Vendor.POSTGRESQL, database.Vendor);
        Assert.Empty(app.Databases);
        Assert.Empty(database.Schemas);
    }

    [Fact]
    public void Website_OptionalBackend_CanBeAbsent()
    {
        var website = new Website("Web", CreateAddress(), "example.org");

        Assert.Null(website.Backend);
        Assert.ThrowsAny<ArgumentException>(() => new Website("Web", CreateAddress(), null!));
    }

    [Fact]
    public void Database_UndefinedVendor_IsRejected()
    {
        Assert.ThrowsAny<ArgumentException>(() => new Database("DB", CreateAddress(), (Vendor)999));
    }

    [Fact]
    public void Graph_CanBeLinkedInBothDirections()
    {
        var rack = new Rack("R01", "Room", 42);
        var server = CreateServer();
        var address = CreateAddress();
        var app = new Application("API", address, false);
        var website = new Website("Web", address, "example.org", app);
        var database = new Database("DB", address, Vendor.MYSQL);

        server.Rack = rack;
        rack.Servers.Add(server);
        app.Server = server;
        website.Server = server;
        database.Server = server;
        server.Services.AddRange(new Service[] { app, website, database });
        app.Website = website;
        database.Application = app;
        app.Databases.Add(database);
        database.Schemas.Add(new Schema("main"));

        Assert.Same(rack, Assert.Single(rack.Servers).Rack);
        Assert.All(server.Services, service => Assert.Same(server, service.Server));
        Assert.Same(website, website.Backend!.Website);
        Assert.Same(app, Assert.Single(app.Databases).Application);
        Assert.Equal("main", Assert.Single(database.Schemas).Name);
    }

    [Fact]
    public void Collections_BelongToEachInstance()
    {
        var first = CreateServer();
        var second = CreateServer();
        var service = new Service("SSH", CreateAddress());
        first.IpAddresses.Add(CreateAddress());
        first.Services.Add(service);
        service.Ports.Add(new Port("22"));

        Assert.Empty(second.IpAddresses);
        Assert.Empty(second.Services);
        Assert.Empty(new Service("HTTP", CreateAddress()).Ports);
        Assert.Single(first.IpAddresses);
        Assert.Single(service.Ports);
    }
}
