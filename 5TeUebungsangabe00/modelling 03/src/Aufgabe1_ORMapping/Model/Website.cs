namespace Aufgabe1_ORMapping.Model;

public class Website : Service
{
    public string Domain { get; private set; }
    public Application? Backend { get; set; }

    protected Website()
    {
        Domain = null!;
    }

    public Website(string name, IP4Address ipAddress, string domain, Application? backend = null)
        : base(name, ipAddress)
    {
        Domain = domain ?? throw new ArgumentNullException(nameof(domain));
        Backend = backend;
    }
}
