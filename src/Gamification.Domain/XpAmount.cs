namespace Gamification.Domain;

/// <summary>
/// Value Object que representa uma quantidade de XP.
/// Imutável e sempre não-negativo.
/// </summary>
public record XpAmount
{
    public int Value { get; init; }

    public XpAmount(int value)
    {
        if (value < 0)
            throw new ArgumentException("XP não pode ser negativo", nameof(value));
        
        Value = value;
    }

    public static XpAmount Zero => new(0);
    
    public static implicit operator int(XpAmount xp) => xp.Value;
    
    public override string ToString() => $"{Value} XP";
}

