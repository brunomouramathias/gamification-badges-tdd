namespace Gamification.Domain.Ports;

/// <summary>
/// Port para gravação atômica de concessões de badges e XP.
/// Implementações devem garantir atomicidade (tudo ou nada).
/// </summary>
public interface IAwardsWriteStore
{
    /// <summary>
    /// Salva atomicamente a concessão de badge, XP (opcional) e log de auditoria.
    /// Se qualquer operação falhar, nenhuma mudança deve ser persistida.
    /// </summary>
    void SalvarConcessaoAtomicamente(
        RewardBadge badge,
        RewardXp? xp,
        RewardLog log);
}

