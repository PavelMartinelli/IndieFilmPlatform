namespace Domain.ValueObject;

public record RatingValue
{
    public RatingValue(int value)
    {
        if(value < 0 || value > 10)
            throw new ArgumentOutOfRangeException($"Value must be between 0 and 10");
        Value = value;
    }
    
    public int Value { get; init; }
}