using Gamification.Domain;
using Gamification.Domain.Ports;

namespace Gamification.Domain.Tests.Fakes;

/// <summary>
/// Implementação fake de IAwardsWriteStore para testes.
/// Armazena as concessões em memória e permite simular falhas.
/// </summary>
public class FakeAwardsWriteStore : IAwardsWriteStore
{
    private readonly List<RewardBadge> _badges = new();
    private readonly List<RewardXp> _xps = new();
    private readonly List<RewardLog> _logs = new();
    
    public bool SimularFalha { get; set; } = false;

    public void SalvarConcessaoAtomicamente(RewardBadge badge, RewardXp? xp, RewardLog log)
    {
        if (SimularFalha)
        {
            throw new InvalidOperationException("Falha simulada na gravação");
        }

        _badges.Add(badge);
        if (xp != null)
        {
            _xps.Add(xp);
        }
        _logs.Add(log);
    }

    // Métodos auxiliares para verificações nos testes

    public IReadOnlyList<RewardBadge> BadgesConcedidas => _badges.AsReadOnly();
    public IReadOnlyList<RewardXp> XpsConcedidos => _xps.AsReadOnly();
    public IReadOnlyList<RewardLog> LogsRegistrados => _logs.AsReadOnly();

    public void Limpar()
    {
        _badges.Clear();
        _xps.Clear();
        _logs.Clear();
        SimularFalha = false;
    }
}

