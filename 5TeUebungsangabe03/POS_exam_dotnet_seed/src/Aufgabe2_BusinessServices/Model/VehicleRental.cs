namespace Aufgabe2_BusinessServices.Model;

public sealed class VehicleRental
{
    internal VehicleRental(
        string contractNumber,
        DateOnly startDate,
        DateOnly plannedReturnDate,
        Money dailyRate,
        RentalStatus status,
        Customer customer)
    {
        ContractNumber = contractNumber;
        StartDate = startDate;
        PlannedReturnDate = plannedReturnDate;
        DailyRate = dailyRate;
        Status = status;
        Customer = customer;
    }

    public string ContractNumber { get; }
    public DateOnly StartDate { get; }
    public DateOnly PlannedReturnDate { get; }
    public Money DailyRate { get; }
    public RentalStatus Status { get; set; }
    public Customer Customer { get; }
    public List<RentalExtension> Extensions { get; } = [];
}
