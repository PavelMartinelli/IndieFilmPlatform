namespace Domain.ValueObject;

public record Year
{
    public Year(int value)
    {
        if (value < 1888 || value > DateTime.Now.Year + 3)
            throw new ArgumentOutOfRangeException($"Year must be between 1888 and {DateTime.Now.Year + 3}");
        Value = value;
    }
    public int Value { get; init; }
}