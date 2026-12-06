using Cocia.Domain.Common;

namespace Cocia.Domain.Institutions;

public sealed class Institution : Entity
{
    public string Name { get; private set; }
    
    /// <summary>
    /// ISO 3166-1 alpha-2, e.g. "ZA", "HK"
    /// </summary>
    public string Country { get; private set; }

    // Private: the only ways in are Create() and EF Core (which binds parameters by name).
    private Institution(string name, string country)
    {
        Name = name;
        Country = country;
    }

    public static Institution Create(string name, string country)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return new Institution(name.Trim(), NormaliseCountry(country));
    }

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
    }

    private static string NormaliseCountry(string country)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(country);
        string code = country.Trim().ToUpperInvariant();

        if (code.Length != 2 || !code.All(char.IsAsciiLetterUpper))
        {
            throw new ArgumentException($"'{country}' is not an ISO 3166-1 alpha-2 country code.", nameof(country));
        }
        
        return code;
    }
}
