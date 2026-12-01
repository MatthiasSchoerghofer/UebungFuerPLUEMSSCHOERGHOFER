using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Model;

[Index(nameof(Code), IsUnique = true)]
public class Depot
{
    public int Id { get; set; }
    public string Code { get; set; }    
    public string Name { get; set; }
    [MinLength(1)]
    public int Capacity { get; set; }
    public bool Covered { get; set; } = true;
    public Address Address { get; set; }
    public List<Vehicle> Vehicles { get; set; }
    
    private Depot(){ }

    public Depot(string code, string name, int capacity, bool covered, Address address, List<Vehicle> vehicles)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Capacity = capacity;
        Covered = covered;
        Address = address ?? throw new ArgumentNullException(nameof(address));
        Vehicles = vehicles ?? throw new ArgumentNullException(nameof(vehicles));
    }
}