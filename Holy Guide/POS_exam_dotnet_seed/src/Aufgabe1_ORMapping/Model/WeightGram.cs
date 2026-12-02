namespace Aufgabe1_ORMapping.Model;

public record WeightGram
{
    public int Value { get; set; }

    public WeightGram(int value)
    {
        if (value is < 1 or > 30000)
        {
            throw new ArgumentException(value.ToString());
        }
        Value =  value;
    }
};