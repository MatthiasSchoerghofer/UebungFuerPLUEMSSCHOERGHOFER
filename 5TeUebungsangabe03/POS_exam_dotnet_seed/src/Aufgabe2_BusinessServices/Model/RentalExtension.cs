namespace Aufgabe2_BusinessServices.Model;

public sealed record RentalExtension(
    string ExtensionNumber,
    DateTime ApprovedAt,
    int ExtraDays);
