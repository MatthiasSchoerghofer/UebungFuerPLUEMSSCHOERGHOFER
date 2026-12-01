using Aufgabe2_BusinessServices.Model;
using Aufgabe2_BusinessServices.Services;

namespace Aufgabe2_BusinessServices.Test;

public sealed class OverdueRentalServiceTests
{
    private static readonly DateOnly DueDate = new(2026, 6, 10);

    [Theory]
    [InlineData(MembershipTier.SILVER, 7, OverdueLevel.WARNING, 7_700L)]
    [InlineData(MembershipTier.GOLD, 30, OverdueLevel.RECOVERY_ORDER, 31_500L)]
    public void ChargesTheTierFeeAtTheEscalationThreshold(
        MembershipTier tier,
        int daysLate,
        OverdueLevel expectedLevel,
        long expectedCents)
    {
        // Arrange
        var rental = CreateRental(tier);
        var service = new OverdueRentalService([rental]);

        // Act
        var assessments = service.GetAssessmentsForOverdueRentals(DueDate.AddDays(daysLate));

        // Assert
        var assessment = Assert.Single(assessments);
        Assert.Equal(expectedLevel, assessment.Level);
        Assert.Equal(new Money(expectedCents, "EUR"), assessment.LateFee);
    }

    [Fact]
    public void ExtensionsPostponeTheFirstOverdueDay()
    {
        // Arrange
        var rental = CreateRental(MembershipTier.BASIC);
        rental.Extensions.Add(new RentalExtension("E1", new DateTime(2026, 6, 5), 1));
        rental.Extensions.Add(new RentalExtension("E2", new DateTime(2026, 6, 8), 3));
        var service = new OverdueRentalService([rental]);
        var extendedDueDate = DueDate.AddDays(4);

        // Act
        var onDueDate = service.GetAssessmentsForOverdueRentals(extendedDueDate);
        var nextDay = service.GetAssessmentsForOverdueRentals(extendedDueDate.AddDays(1));

        // Assert
        Assert.Empty(onDueDate);

        var assessment = Assert.Single(nextDay);
        Assert.Equal(1, assessment.OverdueDays);
        Assert.Equal(OverdueLevel.NOTICE, assessment.Level);
        Assert.Equal(new Money(1_150, "EUR"), assessment.LateFee);
    }

    [Fact]
    public void OnlyTheActiveRentalIsAssessedAfterTheDueDate()
    {
        // Arrange
        var customer = new Customer("K2", "Gruber", MembershipTier.BASIC);
        var start = DueDate.AddDays(-7);
        var rate = new Money(1_000, "EUR");

        var active = customer.AddRental("V1", start, DueDate, rate);
        customer.AddRental("V2", start, DueDate, rate, RentalStatus.RETURNED);
        customer.AddRental("V3", start, DueDate, rate, RentalStatus.CANCELLED);
        customer.AddRental("V4", start, DueDate, rate, RentalStatus.REPORTED_STOLEN);

        var service = new OverdueRentalService(customer.Rentals);

        // Act
        var assessments = service.GetAssessmentsForOverdueRentals(DueDate.AddDays(1));

        // Assert
        var assessment = Assert.Single(assessments);
        Assert.Same(active, assessment.Rental);
    }

    private static VehicleRental CreateRental(MembershipTier tier)
    {
        var customer = new Customer("K1", "Beispiel", tier);

        return customer.AddRental(
            "V1",
            DueDate.AddDays(-7),
            DueDate,
            new Money(1_000, "EUR"));
    }
}
