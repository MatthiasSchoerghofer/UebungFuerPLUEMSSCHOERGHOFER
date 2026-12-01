using Aufgabe3_RestfulApi.Models;

namespace Aufgabe3_RestfulApi.Services;

public interface IVehicleService
{
    IReadOnlyList<Vehicle> GetAll();

    Vehicle? GetById(int id);

    Vehicle? Create(CreateVehicleRequest request);
}

public sealed class VehicleServiceStub : IVehicleService
{
    private readonly List<Vehicle> _vehicles = [];
    private readonly object _gate = new();

    public IReadOnlyList<Vehicle> GetAll()
    {
        lock (_gate)
        {
            return _vehicles.ToArray();
        }
    }

    public Vehicle? GetById(int id)
    {
        lock (_gate)
        {
            return _vehicles.Find(vehicle => vehicle.Id == id);
        }
    }

    public Vehicle? Create(CreateVehicleRequest request)
    {
        lock (_gate)
        {
            if (_vehicles.Any(v => string.Equals(
                v.LicensePlate,
                request.LicensePlate,
                StringComparison.OrdinalIgnoreCase)))
            {
                return null;
            }

            var vehicle = new Vehicle(
                _vehicles.Count + 1,
                request.LicensePlate,
                request.Brand,
                request.Model,
                request.MileageInKm,
                request.IsAvailable,
                []);

            _vehicles.Add(vehicle);
            return vehicle;
        }
    }
}
