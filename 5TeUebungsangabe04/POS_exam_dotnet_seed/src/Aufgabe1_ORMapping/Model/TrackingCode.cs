namespace Aufgabe1_ORMapping.Model;

public sealed record TrackingCode
{
    public string Value { get; }

    public TrackingCode(string value)
    {
        if (value.Length != 11 || !value[3..].All(char.IsDigit)){throw new ArgumentException(value);}
        Value = value;
    }
};