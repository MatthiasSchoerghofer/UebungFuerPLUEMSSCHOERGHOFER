namespace Aufgabe2_BusinessServices.DTOs;

public record ParcelDTO(
    string TrackingCode,
    int Weight,
    string City,
    int ScanCount);