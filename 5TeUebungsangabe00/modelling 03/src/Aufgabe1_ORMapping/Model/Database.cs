namespace Aufgabe1_ORMapping.Model;

public class Database : Service
{
    public Vendor Vendor { get; private set; }
    public List<Schema> Schemas { get; } = new();

    // Die Navigation wird beim Verknüpfen oder beim Laden durch EF Core gesetzt.
    public Application Application { get; set; } = null!;

    protected Database()
    {
    }

    public Database(string name, IP4Address ipAddress, Vendor vendor)
        : base(name, ipAddress)
    {
        if (!Enum.IsDefined(vendor))
        {
            throw new ArgumentOutOfRangeException(nameof(vendor));
        }

        Vendor = vendor;
    }
}
