using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class Transporter : Vehicle
{
    [Range(1, int.MaxValue)]
    public int MaxPayloadInKg { get; set; }
    public bool HasTrailerHitch { get; set; } = false;

    private Transporter()
    {
    }

    public Transporter(
        LicensePlate licensePlate,
        Vin vin,
        string brand,
        string model,
        DateTime firstRegistration,
        int mileageInKm,
        VehicleStatus status,
        FuelType fuelType,
        List<Inspection> inspections,
        int maxPayloadInKg,
        bool hasTrailerHitch = false)
        : base(licensePlate, vin, brand, model, firstRegistration,
            mileageInKm, status, fuelType, inspections)
    {
        MaxPayloadInKg = maxPayloadInKg;
        HasTrailerHitch = hasTrailerHitch;
    }
}
