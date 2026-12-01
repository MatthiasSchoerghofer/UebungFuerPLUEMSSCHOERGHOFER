using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Model;

[Index(nameof(Code), IsUnique = true)]
public class Depot
{
    public int Id { get; private set; }

    [Required]
    public string Code { get; set; } = null!;

    [Required]
    public string Name { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    public bool Covered { get; set; } = true;

    [Required]
    public Address Address { get; set; } = null!;
    public ICollection<Vehicle> Vehicles { get; } = new HashSet<Vehicle>();

    private Depot()
    {
    }

    public Depot(string code, string name, int capacity, Address address)
        : this(code, name, capacity, true, address, [])
    {
    }

    public Depot(
        string code,
        string name,
        int capacity,
        bool covered,
        Address address,
        List<Vehicle> vehicles)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Capacity = capacity;
        Covered = covered;
        Address = address ?? throw new ArgumentNullException(nameof(address));

        ArgumentNullException.ThrowIfNull(vehicles);
        foreach (var vehicle in vehicles)
        {
            Vehicles.Add(vehicle);
            vehicle.Depot = this;
        }
    }
}
