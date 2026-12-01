using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class PassengerCar : Vehicle
{
    [Range(1, int.MaxValue)]
    public int NumberOfSeats { get; set; }
    public Transmission Transmission { get; set; }

    private PassengerCar()
    {
    }

    public PassengerCar(
        LicensePlate licensePlate,
        Vin vin,
        string brand,
        string model,
        DateTime firstRegistration,
        int mileageInKm,
        VehicleStatus status,
        FuelType fuelType,
        List<Inspection> inspections,
        int numberOfSeats,
        Transmission transmission)
        : base(licensePlate, vin, brand, model, firstRegistration,
            mileageInKm, status, fuelType, inspections)
    {
        NumberOfSeats = numberOfSeats;
        Transmission = transmission;
    }
}
