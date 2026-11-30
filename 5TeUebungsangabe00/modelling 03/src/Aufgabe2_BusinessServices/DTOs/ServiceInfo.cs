namespace Aufgabe2_BusinessServices.DTOs;

public record ServiceInfo(
    string Name,
    string Type,
    string IpAddress,
    List<int> Ports);