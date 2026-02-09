namespace MSM.Domain.ValueObjects;

public sealed record Weight
{
    public double Value { get; }

    public Weight(double value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Weight cannot be negative");
        }
        
        Value = value;
    }
}