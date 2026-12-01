using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public sealed record Vin
{
    [Required, RegularExpression("[A-HJ-NPR-Z0-9]{17}")]
    public string Value { get; }

    public Vin(string value)
    {
        Value = value;
        Validator.ValidateObject(this, new ValidationContext(this), validateAllProperties: true);
    }
}
