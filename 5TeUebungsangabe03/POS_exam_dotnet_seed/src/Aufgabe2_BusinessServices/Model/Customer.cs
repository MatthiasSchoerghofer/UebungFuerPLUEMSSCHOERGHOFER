namespace Aufgabe2_BusinessServices.Model;

public sealed class Customer
{
    private readonly List<VehicleRental> _rentals = [];

    public string CustomerNumber { get; }
    public string Name { get; }
    public MembershipTier MembershipTier { get; }
    public IReadOnlyList<VehicleRental> Rentals => _rentals;

    public Customer(string customerNumber, string name, MembershipTier membershipTier)
    {
        CustomerNumber = customerNumber;
        Name = name;
        MembershipTier = membershipTier;
    }

    public VehicleRental AddRental(
        string contractNumber,
        DateOnly startDate,
        DateOnly plannedReturnDate,
        Money dailyRate,
        RentalStatus status = RentalStatus.ACTIVE)
    {
        var rental = new VehicleRental(
            contractNumber,
            startDate,
            plannedReturnDate,
            dailyRate,
            status,
            this);

        _rentals.Add(rental);

        return rental;
    }
}
