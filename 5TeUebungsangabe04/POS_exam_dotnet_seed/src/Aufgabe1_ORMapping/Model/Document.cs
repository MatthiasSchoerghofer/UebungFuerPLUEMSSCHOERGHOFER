namespace Aufgabe1_ORMapping.Model;

public class Document : Shipment
{
    public int Pages { get; set; }

    private Document(){}
    
    public Document(TrackingCode trackingCode, WeightGram weight, ShipmentStatus status, ShippingMethod method, Address address, int pages) : base(trackingCode, weight, status, method, address)
    {
        Pages = pages;
    }
}