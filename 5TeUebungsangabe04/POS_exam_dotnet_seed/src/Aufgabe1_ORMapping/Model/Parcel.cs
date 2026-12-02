namespace Aufgabe1_ORMapping.Model;

public class Parcel : Shipment
{
    public bool IsFragile  { get; set; }
    
    private Parcel(){}

    public Parcel(TrackingCode trackingCode, WeightGram weight, ShipmentStatus status, ShippingMethod method, Address address, bool isFragile) : base(trackingCode, weight, status, method, address)
    {
        IsFragile = isFragile;
    }
}