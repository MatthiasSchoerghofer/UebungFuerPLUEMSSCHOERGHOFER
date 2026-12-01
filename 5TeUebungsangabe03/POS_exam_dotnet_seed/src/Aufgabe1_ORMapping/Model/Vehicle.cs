using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Model;

[Index(nameof(Vin), IsUnique = true)]
[Index(nameof(LicensePlate), IsUnique = true)]
public abstract class Vehicle
{
    public int Id { get; set; }
    public LicensePlate LicensePlate { get; set; }
    public Vin Vin { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public DateTime FirstRegistration { get; set; }
    [Range(1, int.MaxValue)]
    public int mileageInKm { get; set; }
    public VehicleStatus Status { get; set; }
    public FuelType FuelType { get; set; }
    public List<Inspection> Inspections { get; set; }
    
    protected  Vehicle()
    {}

    protected Vehicle(LicensePlate licensePlate, Vin vin, string brand, string model, DateTime firstRegistration,
        int mileageInKm, VehicleStatus status, FuelType fuelType, List<Inspection> inspections)
    {
        LicensePlate = licensePlate ?? throw new ArgumentNullException(nameof(licensePlate));
        Vin = vin ?? throw new ArgumentNullException(nameof(vin));
        Brand = brand ?? throw new ArgumentNullException(nameof(brand));
        Model = model ?? throw new ArgumentNullException(nameof(model));
        FirstRegistration = firstRegistration;
        this.mileageInKm = mileageInKm;
        Status = status;
        FuelType = fuelType;
        Inspections = inspections ?? throw new ArgumentNullException(nameof(inspections));
    }
}