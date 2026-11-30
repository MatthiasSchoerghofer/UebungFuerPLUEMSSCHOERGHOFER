namespace Aufgabe1_ORMapping.Model;

public record Schema
{
    public string Name { get; private set; }
    public bool ReadOnly { get; private set; }

    public Schema(string name, bool readOnly = false)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ReadOnly = readOnly;
    }
}
