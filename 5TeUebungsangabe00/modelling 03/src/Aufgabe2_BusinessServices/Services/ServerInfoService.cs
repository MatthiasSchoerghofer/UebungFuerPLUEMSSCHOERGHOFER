using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe2_BusinessServices.DTOs;

namespace Aufgabe2_BusinessServices.Services;

public class ServerInfoService
{
    private readonly AppDbContext _db;
    
    public ServerInfoService(AppDbContext db)
    {
        _db = db;
    }

    public List<ServerInfo> GetServers()
    {
        var servers = _db.GetServersWithServices();
        var result = new List<ServerInfo>();

        foreach (var server in servers)
        {
            var services = server.Services.Select(service => new ServiceInfo(
                service.Name,
                service.GetType().Name,
                service.IpAddress.ToString(),
                service.Ports.Select(p=> int.Parse(p.Value)).ToList()
            )).ToList();

            result.Add(new ServerInfo(server.Name, services));
        }
        
        return result;
    }
}