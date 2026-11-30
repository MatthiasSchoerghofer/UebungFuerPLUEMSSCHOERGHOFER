using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class Rack
{
    [Key]
    public string Key { get; private set; }
    public string Name { get; private set; }
    public int NumberOfSlots { get; private set; }
    public bool Lockable { get; private set; }
    public int? UplinkInMBit { get; private set; }
    public int? PowerSupplyInWatt { get; private set; }
    public List<Server> Servers { get; } = new();

    public Rack(
        string key,
        string name,
        int numberOfSlots,
        bool lockable = true,
        int? uplinkInMBit = null,
        int? powerSupplyInWatt = null)
    {
        Key = key ?? throw new ArgumentNullException(nameof(key));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        NumberOfSlots = numberOfSlots;
        Lockable = lockable;
        UplinkInMBit = uplinkInMBit;
        PowerSupplyInWatt = powerSupplyInWatt;
    }
}
