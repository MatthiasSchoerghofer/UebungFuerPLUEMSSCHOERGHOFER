using Aufgabe2_BusinessServices.DTOs;

namespace Aufgabe2_BusinessServices.Services;

public interface IShipmentService
{
    List<ParcelDto> GetDeliveredParcels();
}