using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class Parcel : Shipment
{
    [Required]
    public bool IsFragile { get; set; } = false;

    private Parcel(){}
    
    public Parcel(TrackingCode trackingCode, WeightGram weight, ShipmentStatus status, ShippingMethod method, 
        Address address, bool isFragile) : base(trackingCode, weight, status, method, address)
    {
        IsFragile = isFragile;
    }
}