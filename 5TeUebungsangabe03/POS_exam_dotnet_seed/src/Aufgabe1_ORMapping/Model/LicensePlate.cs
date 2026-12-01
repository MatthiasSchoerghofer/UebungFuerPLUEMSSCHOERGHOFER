using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public sealed record LicensePlate
{
    [Required, StringLength(12, MinimumLength = 4)]
    public string Value { get; }

    public LicensePlate(string value)
    {
        Value = value;
        Validator.ValidateObject(this, new ValidationContext(this), validateAllProperties: true);
    }
}
