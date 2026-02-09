namespace MSM.Domain.ValueObjects;

public sealed record Length
{
    public double Value { get; }

    public Length(double value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Length cannot be negative");
        }
        
        Value = value;
    }
}