namespace Gamification.Domain;

/// <summary>
/// Value Object que representa o identificador único de uma badge.
/// Imutável e sempre não-vazio.
/// </summary>
public record BadgeSlug
{
    public string Value { get; init; }

    public BadgeSlug(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Badge slug não pode ser vazio", nameof(value));
        
        Value = value.Trim().ToLowerInvariant();
    }

    public static implicit operator string(BadgeSlug slug) => slug.Value;
    
    public override string ToString() => Value;
}

