using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Model;

[Owned]
public record ScanEntry(DateTime TimeStamp, string Location);