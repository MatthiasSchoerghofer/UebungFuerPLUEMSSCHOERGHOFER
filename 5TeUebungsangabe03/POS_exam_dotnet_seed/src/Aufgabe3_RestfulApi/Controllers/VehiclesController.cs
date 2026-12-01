using System.ComponentModel.DataAnnotations;
using Aufgabe3_RestfulApi.Models;
using Aufgabe3_RestfulApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aufgabe3_RestfulApi.Controllers;

[ApiController]
[Route("api/vehicles")]
public sealed class VehiclesController(IVehicleService service) : ControllerBase
{
    [HttpGet(Name = nameof(GetVehicles))]
    public IActionResult GetVehicles(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, int.MaxValue)] int? pageSize = null)
    {
        var vehicles = service.GetAll();
        var items = GetPage(
            vehicles,
            page,
            pageSize,
            number => Url.RouteUrl(nameof(GetVehicles), new { page = number, pageSize })!);

        return Ok(items.Select(Represent));
    }

    [HttpGet("{id:int}", Name = nameof(GetVehicle))]
    public IActionResult GetVehicle(int id)
    {
        var vehicle = service.GetById(id);

        return vehicle is null ? NotFound() : Ok(Represent(vehicle));
    }

    [HttpPost]
    public IActionResult CreateVehicle(CreateVehicleRequest request)
    {
        var vehicle = service.Create(request);

        return vehicle is null
            ? Conflict()
            : CreatedAtRoute(
                nameof(GetVehicle),
                new { id = vehicle.Id },
                Represent(vehicle));
    }

    [HttpGet("{id:int}/maintenance", Name = nameof(GetMaintenance))]
    public IActionResult GetMaintenance(
        int id,
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, int.MaxValue)] int? pageSize = null)
    {
        var vehicle = service.GetById(id);
        if (vehicle is null)
        {
            return NotFound();
        }

        Response.Headers.Append(
            "Link",
            $"<{Url.RouteUrl(nameof(GetVehicle), new { id })}>; rel=\"up\"");
        
        return Ok(GetPage(
            vehicle.MaintenanceRecords,
            page,
            pageSize,
            number => Url.RouteUrl(nameof(GetMaintenance), new { id, page = number, pageSize })!));
    }

    private IEnumerable<T> GetPage<T>(
        IReadOnlyList<T> items,
        int page,
        int? pageSize,
        Func<int, string> url)
    {
        int size = pageSize ?? Math.Max(1, items.Count);
        long offset = ((long)page - 1) * size;

        Response.Headers.Append("Link", $"<{url(page)}>; rel=\"self\"");

        if (page > 1)
        {
            Response.Headers.Append("Link", $"<{url(page - 1)}>; rel=\"prev\"");
        }

        if (offset + size < items.Count)
        {
            Response.Headers.Append("Link", $"<{url(page + 1)}>; rel=\"next\"");
        }

        return offset >= items.Count ? [] : items.Skip((int)offset).Take(size);
    }

    private object Represent(Vehicle vehicle) => new
    {
        vehicle.Id,
        vehicle.LicensePlate,
        vehicle.Brand,
        vehicle.Model,
        vehicle.MileageInKm,
        vehicle.IsAvailable,
        vehicle.MaintenanceRecords,
        _links = new
        {
            self = Url.RouteUrl(nameof(GetVehicle), new { id = vehicle.Id }),
            maintenance = Url.RouteUrl(nameof(GetMaintenance), new { id = vehicle.Id }),
            collection = Url.RouteUrl(nameof(GetVehicles))
        }
    };
}
