using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.DTOs;

namespace Aufgabe2_BusinessServices.Mapper;

public static class ShipmentMapper
{
    public static ParcelDto ToDto(Parcel parcel)
    {
        return new ParcelDto(
            parcel.TrackingCode.Value,
            parcel.Weight.Value,
            parcel.Address.City,
            parcel.Scans.Count);
    }
    
}