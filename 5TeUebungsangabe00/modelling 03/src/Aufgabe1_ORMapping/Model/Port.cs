using System.Globalization;

namespace Aufgabe1_ORMapping.Model;

public class Port
{
    public string Value { get; }

    public Port(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int port)
            || port < 1 || port > 65535)
        {
            throw new ArgumentException("Der Port muss eine Zahl zwischen 1 und 65535 sein.", nameof(value));
        }

        Value = value;
    }

    public override string ToString() => Value;
}
