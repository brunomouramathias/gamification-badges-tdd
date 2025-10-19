namespace Gamification.Domain;

/// <summary>
/// Entidade que representa a concessão de XP bônus a um estudante.
/// Corresponde à tabela rewards_xp mencionada no enunciado.
/// </summary>
public class RewardXp
{
    public Guid Id { get; init; }
    public string StudentId { get; init; }
    public string ThemeId { get; init; }
    public string MissionId { get; init; }
    public XpAmount Amount { get; init; }
    public DateTimeOffset AwardedAt { get; init; }
    public string Reason { get; init; }

    public RewardXp(
        string studentId,
        string themeId,
        string missionId,
        XpAmount amount,
        DateTimeOffset awardedAt,
        string reason)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("StudentId não pode ser vazio", nameof(studentId));
        if (string.IsNullOrWhiteSpace(themeId))
            throw new ArgumentException("ThemeId não pode ser vazio", nameof(themeId));
        if (string.IsNullOrWhiteSpace(missionId))
            throw new ArgumentException("MissionId não pode ser vazio", nameof(missionId));
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason não pode ser vazio", nameof(reason));

        Id = Guid.NewGuid();
        StudentId = studentId;
        ThemeId = themeId;
        MissionId = missionId;
        Amount = amount;
        AwardedAt = awardedAt;
        Reason = reason;
    }
}

