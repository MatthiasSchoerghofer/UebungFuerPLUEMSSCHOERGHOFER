using Aufgabe2_BusinessServices.Model;

namespace Aufgabe2_BusinessServices.DTOs;

public sealed record OverdueAssessment(
    VehicleRental Rental,
    DateOnly EffectiveReturnDate,
    int OverdueDays,
    OverdueLevel Level,
    Money BaseFee,
    Money Surcharge,
    Money LateFee);
