namespace Aufgabe1_ORMapping.Model;

public class Application : Service
{
    public bool Public { get; private set; }
    public List<Database> Databases { get; } = new();
    public Website? Website { get; set; }

    protected Application()
    {
    }

    public Application(string name, IP4Address ipAddress, bool @public)
        : base(name, ipAddress)
    {
        Public = @public;
    }
}