using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public abstract class Shipment
{
    public int Id { get; set; }
    [Required]
    public TrackingCode TrackingCode { get; set; }
    [Required]
    public WeightGram Weight  { get; set; }
    [Required]
    public ShipmentStatus Status { get; set; }
    [Required]
    public ShippingMethod Method { get; set; }
    [Required]
    public Address Address { get; set; }

    public List<ScanEntry> Scans { get; set; } = new();
    
    protected  Shipment() {}

    protected Shipment(TrackingCode trackingCode, WeightGram weight, ShipmentStatus status, ShippingMethod method,
        Address address)
    {
        TrackingCode = trackingCode ?? throw new ArgumentNullException(nameof(trackingCode));
        Weight = weight ?? throw new ArgumentNullException(nameof(weight));
        Status = status;
        Method = method;
        Address = address ?? throw new ArgumentNullException(nameof(address));
    }
}