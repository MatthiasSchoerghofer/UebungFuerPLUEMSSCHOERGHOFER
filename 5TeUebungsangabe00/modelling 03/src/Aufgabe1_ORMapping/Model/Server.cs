namespace Aufgabe1_ORMapping.Model;

public class Server
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Type { get; private set; }
    public string? Manufacturer { get; private set; }
    public Distro Distro { get; private set; }
    public string? Version { get; private set; }
    public DateTime LastUpdated { get; private set; }
    public Stage Stage { get; private set; }
    public List<IP4Address> IpAddresses { get; } = new();
    public int NumberOfCores { get; private set; }
    public int MemoryInGB { get; private set; }
    public int DiskSpaceInGB { get; private set; }
    public List<Service> Services { get; } = new();

    // Die Navigation wird beim Verknüpfen mit einem Rack oder beim Laden durch EF Core gesetzt.
    public Rack Rack { get; set; } = null!;

    public Server(
        string name,
        string? type,
        string? manufacturer,
        Distro distro,
        string? version,
        DateTime lastUpdated,
        Stage stage,
        int numberOfCores,
        int memoryInGB,
        int diskSpaceInGB)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Der Servername darf nicht leer sein.", nameof(name));
        }

        if (!Enum.IsDefined(distro))
        {
            throw new ArgumentOutOfRangeException(nameof(distro));
        }

        if (!Enum.IsDefined(stage))
        {
            throw new ArgumentOutOfRangeException(nameof(stage));
        }

        if (numberOfCores <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(numberOfCores), "Die Anzahl der Kerne muss positiv sein.");
        }

        if (memoryInGB <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(memoryInGB), "Der Arbeitsspeicher muss positiv sein.");
        }

        if (diskSpaceInGB <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(diskSpaceInGB), "Der Speicherplatz muss positiv sein.");
        }

        Name = name;
        Type = type;
        Manufacturer = manufacturer;
        Distro = distro;
        Version = version;
        LastUpdated = lastUpdated;
        Stage = stage;
        NumberOfCores = numberOfCores;
        MemoryInGB = memoryInGB;
        DiskSpaceInGB = diskSpaceInGB;
    }
}
