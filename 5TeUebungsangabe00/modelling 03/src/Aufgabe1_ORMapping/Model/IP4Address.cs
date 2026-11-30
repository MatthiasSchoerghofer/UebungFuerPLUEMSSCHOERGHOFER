namespace Aufgabe1_ORMapping.Model;

public class IP4Address
{
    private readonly int[] _value;

    // Kopien verhindern, dass Aufrufer die geprüften Oktette nachträglich verändern.
    public int[] Value => (int[])_value.Clone();

    public IP4Address(int[] value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value.Length != 4)
        {
            throw new ArgumentException("Eine IPv4-Adresse muss genau vier Oktette enthalten.", nameof(value));
        }

        foreach (int octet in value)
        {
            if (octet < 0 || octet > 255)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Jedes Oktett muss zwischen 0 und 255 liegen.");
            }
        }

        _value = (int[])value.Clone();
    }

    public override string ToString() => string.Join(".", _value);
}
