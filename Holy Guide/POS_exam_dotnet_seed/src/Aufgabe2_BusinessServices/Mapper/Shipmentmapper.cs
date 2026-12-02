using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.DTOs;

namespace Aufgabe2_BusinessServices.Mapper;

public class Shipmentmapper
{
    public static ParcelDTO ToDto(Parcel p)
    {
        return new ParcelDTO(
            p.TrackingCode.Value,
            p.Weight.Value,
            p.Address.City,
            p.Scans.Count);
    }
}