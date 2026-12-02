namespace Aufgabe2_BusinessServices.DTOs;

public record ParcelDto(
    string TrackingCode,
    int Weight,
    string City,
    int ScanCount);