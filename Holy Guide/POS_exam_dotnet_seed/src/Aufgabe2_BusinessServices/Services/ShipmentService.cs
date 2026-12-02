using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.DTOs;
using Aufgabe2_BusinessServices.Mapper;

namespace Aufgabe2_BusinessServices.Services;

public class ShipmentService : IShipmentService
{
    private readonly AppDbContext _db;
    
    public ShipmentService(AppDbContext dbContext)
    {
        _db = dbContext;
    }


    public List<ParcelDTO> GetDeliveredParcels()
    {
        return _db.Shipments.OfType<Parcel>()
            .Where(p => p.Status == ShipmentStatus.Delivered)
            .OrderBy(p => p.TrackingCode.Value)
            .Select(Shipmentmapper.ToDto).ToList();
    }
}