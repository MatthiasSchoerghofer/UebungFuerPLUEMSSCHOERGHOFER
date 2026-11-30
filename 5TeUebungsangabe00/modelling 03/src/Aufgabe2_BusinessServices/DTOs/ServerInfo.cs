namespace Aufgabe2_BusinessServices.DTOs;

public record ServerInfo(
        string Name,
        List<ServiceInfo> Services);