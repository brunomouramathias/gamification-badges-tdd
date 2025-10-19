using Gamification.Domain.Policies;
using Gamification.Domain.Ports;

namespace Gamification.Domain;

/// <summary>
/// Serviço de domínio responsável pela concessão de badges.
/// Implementa todas as regras de negócio: unicidade, elegibilidade,
/// janelas de bônus, idempotência, atomicidade e auditoria.
/// </summary>
public class AwardBadgeService
{
    private readonly IAwardsReadStore _readStore;
    private readonly IAwardsWriteStore _writeStore;

    public AwardBadgeService(IAwardsReadStore readStore, IAwardsWriteStore writeStore)
    {
        _readStore = readStore ?? throw new ArgumentNullException(nameof(readStore));
        _writeStore = writeStore ?? throw new ArgumentNullException(nameof(writeStore));
    }

    /// <summary>
    /// Concede uma badge a um estudante após conclusão de missão.
    /// Implementa: unicidade, elegibilidade, janelas de bônus, idempotência, atomicidade e auditoria.
    /// </summary>
    /// <param name="studentId">ID do estudante</param>
    /// <param name="themeId">ID do tema</param>
    /// <param name="missionId">ID da missão</param>
    /// <param name="badgeSlug">Identificador da badge</param>
    /// <param name="now">Momento atual (para cálculo de bônus)</param>
    /// <param name="requestId">ID opcional da requisição (para idempotência)</param>
    /// <returns>Resultado da concessão</returns>
    public AwardResult ConcederBadge(
        string studentId,
        string themeId,
        string missionId,
        BadgeSlug badgeSlug,
        DateTimeOffset now,
        string? requestId = null)
    {
        // Validações básicas
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("StudentId não pode ser vazio", nameof(studentId));
        if (string.IsNullOrWhiteSpace(themeId))
            throw new ArgumentException("ThemeId não pode ser vazio", nameof(themeId));
        if (string.IsNullOrWhiteSpace(missionId))
            throw new ArgumentException("MissionId não pode ser vazio", nameof(missionId));

        // REGRA: Idempotência por requestId
        if (!string.IsNullOrWhiteSpace(requestId))
        {
            var existingByRequestId = _readStore.ObterPorRequestId(requestId);
            if (existingByRequestId != null)
            {
                return AwardResult.AlreadyAwarded(
                    existingByRequestId,
                    "Badge já concedida (requestId duplicado)");
            }
        }

        // REGRA: Unicidade por chave natural
        if (_readStore.BadgeJaConcedida(studentId, themeId, missionId, badgeSlug))
        {
            throw new BadgeAlreadyAwardedException(studentId, badgeSlug);
        }

        // REGRA: Elegibilidade - estudante deve ter concluído a missão
        if (!_readStore.MissaoConcluida(studentId, missionId))
        {
            throw new NotEligibleException("Missão não foi concluída");
        }

        // Obter configuração do tema para cálculo de bônus
        var themeConfig = _readStore.ObterConfiguracaoTema(themeId);
        if (themeConfig == null)
        {
            throw new NotEligibleException($"Configuração do tema '{themeId}' não encontrada");
        }

        // REGRA: Janelas de Bônus - calcular XP baseado no momento
        var bonusResult = BonusPolicy.CalcularBonus(
            now,
            themeConfig.BonusStartDate,
            themeConfig.BonusFullWeightEndDate,
            themeConfig.BonusFinalDate,
            themeConfig.XpFullWeight,
            themeConfig.XpReducedWeight);

        // Criar entidades de concessão
        var rewardBadge = new RewardBadge(
            studentId,
            themeId,
            missionId,
            badgeSlug,
            now,
            requestId);

        RewardXp? rewardXp = null;
        if (bonusResult.Amount.Value > 0)
        {
            rewardXp = new RewardXp(
                studentId,
                themeId,
                missionId,
                bonusResult.Amount,
                now,
                bonusResult.Justificativa);
        }

        // REGRA: Auditoria - registrar a ação
        var log = new RewardLog(
            studentId,
            "mission_completion",
            "award_badge",
            $"Badge '{badgeSlug}' concedida. XP: {bonusResult.Amount}. Razão: {bonusResult.Justificativa}",
            now);

        // REGRA: Atomicidade - salvar tudo junto ou nada
        _writeStore.SalvarConcessaoAtomicamente(rewardBadge, rewardXp, log);

        return AwardResult.Success(rewardBadge, rewardXp, bonusResult.Justificativa);
    }
}

/// <summary>
/// Resultado da tentativa de concessão de badge.
/// </summary>
public record AwardResult
{
    public bool IsSuccess { get; init; }
    public RewardBadge Badge { get; init; } = null!;
    public RewardXp? Xp { get; init; }
    public string Message { get; init; } = string.Empty;

    private AwardResult() { }

    public static AwardResult Success(RewardBadge badge, RewardXp? xp, string message)
        => new()
        {
            IsSuccess = true,
            Badge = badge,
            Xp = xp,
            Message = message
        };

    public static AwardResult AlreadyAwarded(RewardBadge existingBadge, string message)
        => new()
        {
            IsSuccess = true,
            Badge = existingBadge,
            Message = message
        };
}

