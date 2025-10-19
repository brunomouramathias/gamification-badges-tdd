namespace Gamification.Domain.Ports;

/// <summary>
/// Port para consultas relacionadas a concessão de badges.
/// Permite verificar elegibilidade e evitar duplicações.
/// </summary>
public interface IAwardsReadStore
{
    /// <summary>
    /// Verifica se o estudante concluiu a missão especificada.
    /// </summary>
    bool MissaoConcluida(string studentId, string missionId);

    /// <summary>
    /// Verifica se a badge já foi concedida ao estudante para esta missão.
    /// Usa a chave natural: (studentId, themeId, missionId, badgeSlug).
    /// </summary>
    bool BadgeJaConcedida(string studentId, string themeId, string missionId, BadgeSlug badgeSlug);

    /// <summary>
    /// Verifica se já existe uma concessão com o requestId especificado.
    /// Usado para idempotência baseada em requestId.
    /// </summary>
    RewardBadge? ObterPorRequestId(string requestId);

    /// <summary>
    /// Obtém as configurações de janelas de bônus do tema.
    /// </summary>
    ThemeConfig? ObterConfiguracaoTema(string themeId);
}

/// <summary>
/// Configuração de um tema, incluindo janelas de bônus.
/// </summary>
public record ThemeConfig
{
    public string ThemeId { get; init; } = string.Empty;
    public DateTimeOffset? BonusStartDate { get; init; }
    public DateTimeOffset? BonusFullWeightEndDate { get; init; }
    public DateTimeOffset? BonusFinalDate { get; init; }
    public XpAmount XpBase { get; init; } = XpAmount.Zero;
    public XpAmount XpFullWeight { get; init; } = XpAmount.Zero;
    public XpAmount XpReducedWeight { get; init; } = XpAmount.Zero;
}

