using System.Text.RegularExpressions;

namespace NetCoreAuth.Domain.ValueObject;

public record Email
{
    public string Value { get; init; }

    private Email() { }

    public static Email Create(string value)
    {
        string pattern = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";

        if (!Regex.IsMatch(value, pattern))
            throw new ArgumentException("Invalid email");

        return new ()
        {
            Value = value
        };
    }
}
