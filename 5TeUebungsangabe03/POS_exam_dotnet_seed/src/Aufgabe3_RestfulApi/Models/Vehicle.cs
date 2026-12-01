using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Aufgabe3_RestfulApi.Models;

public sealed class CreateVehicleRequest
{
    [Required]
    public required string LicensePlate { get; init; }

    [Required]
    public required string Brand { get; init; }

    [Required]
    public required string Model { get; init; }

    [Range(0, int.MaxValue)]
    public required int MileageInKm { get; init; }

    public required bool IsAvailable { get; init; }
}

public sealed record Vehicle(
    int Id,
    string LicensePlate,
    string Brand,
    string Model,
    int MileageInKm,
    bool IsAvailable,
    IReadOnlyList<MaintenanceRecord> MaintenanceRecords);

[JsonConverter(typeof(JsonStringEnumConverter<MaintenanceType>))]
public enum MaintenanceType
{
    INSPECTION,
    REPAIR,
    TIRE_CHANGE,
    CLEANING
}

public sealed record MaintenanceRecord(
    int Id,
    MaintenanceType MaintenanceType,
    string Summary,
    string? WorkshopName,
    DateTime ScheduledAt,
    DateTime? CompletedAt);
