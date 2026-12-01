using Aufgabe2_BusinessServices.DTOs;
using Aufgabe2_BusinessServices.Model;

namespace Aufgabe2_BusinessServices.Services;

public sealed class OverdueRentalService
{
    private readonly IReadOnlyList<VehicleRental> _rentals;

    public OverdueRentalService(IReadOnlyList<VehicleRental> rentals)
    {
        _rentals = rentals;
    }

    public IReadOnlyList<OverdueAssessment> GetAssessmentsForOverdueRentals(
        DateOnly referenceDate)
    {
        return _rentals
            .Where(rental => rental.Status == RentalStatus.ACTIVE)
            .Select(rental => new
            {
                Rental = rental,
                EffectiveReturnDate = rental.PlannedReturnDate.AddDays(
                    rental.Extensions.Sum(extension => extension.ExtraDays))
            })
            .Where(item => item.EffectiveReturnDate < referenceDate)
            .Select(item => Assess(item.Rental, item.EffectiveReturnDate, referenceDate))
            .ToList();
    }

    private static OverdueAssessment Assess(
        VehicleRental rental,
        DateOnly effectiveReturnDate,
        DateOnly referenceDate)
    {
        int days = referenceDate.DayNumber - effectiveReturnDate.DayNumber;

        var (noticeDays, warningDays, recoveryDays, surchargeRate) = rental.Customer.MembershipTier switch
        {
            MembershipTier.BASIC => (1, 5, 14, 0.15m),
            MembershipTier.SILVER => (2, 7, 21, 0.10m),
            MembershipTier.GOLD => (3, 10, 30, 0.05m),
            _ => throw new ArgumentOutOfRangeException(nameof(rental), "Unknown membership tier.")
        };

        OverdueLevel level = days switch
        {
            _ when days >= recoveryDays => OverdueLevel.RECOVERY_ORDER,
            _ when days >= warningDays => OverdueLevel.WARNING,
            _ when days >= noticeDays => OverdueLevel.NOTICE,
            _ => OverdueLevel.NONE
        };

        long baseCents = checked(days * rental.DailyRate.AmountInCents);
        long surchargeCents = (long)decimal.Round(
            baseCents * surchargeRate,
            0,
            MidpointRounding.AwayFromZero);
        long lateFeeCents = checked(baseCents + surchargeCents);
        string currency = rental.DailyRate.CurrencyCode;

        return new OverdueAssessment(
            rental,
            effectiveReturnDate,
            days,
            level,
            new Money(baseCents, currency),
            new Money(surchargeCents, currency),
            new Money(lateFeeCents, currency));
    }
}
