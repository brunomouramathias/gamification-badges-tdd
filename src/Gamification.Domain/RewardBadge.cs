namespace Gamification.Domain;

/// <summary>
/// Entidade que representa a concessão de uma badge a um estudante.
/// Corresponde à tabela rewards_badge mencionada no enunciado.
/// </summary>
public class RewardBadge
{
    public Guid Id { get; init; }
    public string StudentId { get; init; }
    public string ThemeId { get; init; }
    public string MissionId { get; init; }
    public BadgeSlug BadgeSlug { get; init; }
    public DateTimeOffset AwardedAt { get; init; }
    public string? RequestId { get; init; }

    public RewardBadge(
        string studentId,
        string themeId,
        string missionId,
        BadgeSlug badgeSlug,
        DateTimeOffset awardedAt,
        string? requestId = null)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("StudentId não pode ser vazio", nameof(studentId));
        if (string.IsNullOrWhiteSpace(themeId))
            throw new ArgumentException("ThemeId não pode ser vazio", nameof(themeId));
        if (string.IsNullOrWhiteSpace(missionId))
            throw new ArgumentException("MissionId não pode ser vazio", nameof(missionId));

        Id = Guid.NewGuid();
        StudentId = studentId;
        ThemeId = themeId;
        MissionId = missionId;
        BadgeSlug = badgeSlug;
        AwardedAt = awardedAt;
        RequestId = requestId;
    }

    /// <summary>
    /// Verifica se esta concessão corresponde à chave natural (studentId, themeId, missionId, badgeSlug).
    /// </summary>
    public bool MatchesNaturalKey(string studentId, string themeId, string missionId, BadgeSlug badgeSlug)
    {
        return StudentId == studentId 
            && ThemeId == themeId 
            && MissionId == missionId 
            && BadgeSlug.Value == badgeSlug.Value;
    }
}

