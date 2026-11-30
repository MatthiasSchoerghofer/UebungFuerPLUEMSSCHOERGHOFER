namespace Aufgabe1_ORMapping.Model;

public class Service
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public IP4Address IpAddress { get; private set; }
    public List<Port> Ports { get; } = new();

    // Die Navigation wird beim Verknüpfen mit einem Server oder beim Laden durch EF Core gesetzt.
    public Server Server { get; set; } = null!;

    protected Service()
    {
        Name = null!;
        IpAddress = null!;
    }

    public Service(string name, IP4Address ipAddress)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        IpAddress = ipAddress ?? throw new ArgumentNullException(nameof(ipAddress));
    }
}
