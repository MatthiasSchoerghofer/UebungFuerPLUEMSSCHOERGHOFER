using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Model;

[Index(nameof(Vin), IsUnique = true)]
[Index(nameof(LicensePlate), IsUnique = true)]
public abstract class Vehicle
{
    public int Id { get; private set; }
    public int DepotId { get; private set; }

    [Required]
    public Depot Depot { get; set; } = null!;

    [Required]
    public LicensePlate LicensePlate { get; set; } = null!;

    [Required]
    public Vin Vin { get; set; } = null!;

    [Required]
    public string Brand { get; set; } = null!;

    [Required]
    public string Model { get; set; } = null!;
    public DateTime FirstRegistration { get; set; }

    [Range(0, int.MaxValue)]
    public int MileageInKm { get; set; }
    public VehicleStatus Status { get; set; }
    public FuelType FuelType { get; set; }
    public List<Inspection> Inspections { get; private set; } = [];

    protected Vehicle()
    {
    }

    protected Vehicle(
        LicensePlate licensePlate,
        Vin vin,
        string brand,
        string model,
        DateTime firstRegistration,
        int mileageInKm,
        VehicleStatus status,
        FuelType fuelType,
        List<Inspection> inspections)
    {
        LicensePlate = licensePlate ?? throw new ArgumentNullException(nameof(licensePlate));
        Vin = vin ?? throw new ArgumentNullException(nameof(vin));
        Brand = brand ?? throw new ArgumentNullException(nameof(brand));
        Model = model ?? throw new ArgumentNullException(nameof(model));
        FirstRegistration = firstRegistration;
        MileageInKm = mileageInKm;
        Status = status;
        FuelType = fuelType;
        Inspections = inspections ?? throw new ArgumentNullException(nameof(inspections));
    }
}
