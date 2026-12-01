using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Aufgabe3_RestfulApi.Models;
using NSubstitute;

namespace Aufgabe3_RestfulApi.Test;

public sealed class Aufgabe3Tests : IDisposable
{
    private readonly TestWebApplicationFactory _factory = new();
    private readonly HttpClient _client;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static readonly MaintenanceRecord Inspection = new(
        7,
        MaintenanceType.INSPECTION,
        "Jahresservice",
        null,
        new DateTime(2026, 6, 10, 8, 30, 0),
        null);

    private static readonly Vehicle Car = new(
        1,
        "W-48219K",
        "Skoda",
        "Octavia",
        42_500,
        true,
        [Inspection]);

    public Aufgabe3Tests()
    {
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetFirstPageLinksToVehicleMaintenance()
    {
        // Arrange
        _factory.VehicleService
            .GetAll()
            .Returns(new[] { Car, Car with { Id = 2 } });
        _factory.VehicleService.GetById(Car.Id).Returns(Car);

        // Act
        var page = await _client.GetFromJsonAsync<JsonElement[]>(
            "/api/vehicles?pageSize=1",
            Token);

        // Assert
        var vehicle = Assert.Single(page!);
        Assert.Equal(Car.Id, vehicle.GetProperty("id").GetInt32());

        // Act: Dem Wartungslink aus der Fahrzeugliste folgen.
        var link = vehicle
            .GetProperty("_links")
            .GetProperty("maintenance")
            .GetString();

        var records = await _client.GetFromJsonAsync<MaintenanceRecord[]>(link, Token);

        // Assert
        Assert.Equal(Inspection, Assert.Single(records!));
    }

    [Fact]
    public async Task CreateVehicleReturnsCreatedAndLocation()
    {
        // Arrange
        _factory.VehicleService
            .Create(Arg.Any<CreateVehicleRequest>())
            .Returns(Car);

        var request = new
        {
            Car.LicensePlate,
            Car.Brand,
            Car.Model,
            Car.MileageInKm,
            Car.IsAvailable
        };

        // Act
        using var response = await _client.PostAsJsonAsync("/api/vehicles", request, Token);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("/api/vehicles/1", response.Headers.Location!.AbsolutePath);

        _factory.VehicleService
            .Received(1)
            .Create(Arg.Is<CreateVehicleRequest>(v => v.LicensePlate == Car.LicensePlate));
    }

    [Fact]
    public async Task NegativeMileageReturnsBadRequestBeforeCallingService()
    {
        // Arrange
        var request = new
        {
            Car.LicensePlate,
            Car.Brand,
            Car.Model,
            MileageInKm = -1,
            Car.IsAvailable
        };

        // Act
        using var response = await _client.PostAsJsonAsync("/api/vehicles", request, Token);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        _factory.VehicleService
            .DidNotReceive()
            .Create(Arg.Any<CreateVehicleRequest>());
    }

    [Fact]
    public async Task GetUnknownVehicleReturnsNotFound()
    {
        // Arrange
        _factory.VehicleService.GetById(99).Returns((Vehicle?)null);

        // Act
        using var response = await _client.GetAsync("/api/vehicles/99", Token);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}
