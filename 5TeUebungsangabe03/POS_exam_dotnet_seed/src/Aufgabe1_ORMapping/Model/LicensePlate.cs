using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Model;

[Owned]
public record LicensePlate
{
    public string Value { get; set; }

    public LicensePlate(string value)
    {
        if (string.IsNullOrWhiteSpace(value) && 
            value.Length is <= 12 and >= 4)
        {
            throw new ArgumentNullException(nameof(value));
        }

        Value = value;
    }
};