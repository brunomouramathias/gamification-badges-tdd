using Gamification.Domain;
using Gamification.Domain.Ports;

namespace Gamification.Domain.Tests.Fakes;

/// <summary>
/// Implementação fake de IAwardsReadStore para testes.
/// Permite configurar comportamentos específicos em cada teste.
/// </summary>
public class FakeAwardsReadStore : IAwardsReadStore
{
    private readonly Dictionary<string, bool> _missoesConcluidasPorEstudante = new();
    private readonly HashSet<string> _badgesConcedidas = new();
    private readonly Dictionary<string, RewardBadge> _concessoesPorRequestId = new();
    private readonly Dictionary<string, ThemeConfig> _configuracoesDeTemasId = new();

    public bool MissaoConcluida(string studentId, string missionId)
    {
        var key = $"{studentId}|{missionId}";
        return _missoesConcluidasPorEstudante.GetValueOrDefault(key, false);
    }

    public bool BadgeJaConcedida(string studentId, string themeId, string missionId, BadgeSlug badgeSlug)
    {
        var key = $"{studentId}|{themeId}|{missionId}|{badgeSlug.Value}";
        return _badgesConcedidas.Contains(key);
    }

    public RewardBadge? ObterPorRequestId(string requestId)
    {
        return _concessoesPorRequestId.GetValueOrDefault(requestId);
    }

    public ThemeConfig? ObterConfiguracaoTema(string themeId)
    {
        return _configuracoesDeTemasId.GetValueOrDefault(themeId);
    }

    // Métodos auxiliares para configurar o fake nos testes

    public void ConfigurarMissaoConcluida(string studentId, string missionId, bool concluida = true)
    {
        var key = $"{studentId}|{missionId}";
        _missoesConcluidasPorEstudante[key] = concluida;
    }

    public void ConfigurarBadgeConcedida(string studentId, string themeId, string missionId, BadgeSlug badgeSlug)
    {
        var key = $"{studentId}|{themeId}|{missionId}|{badgeSlug.Value}";
        _badgesConcedidas.Add(key);
    }

    public void ConfigurarConcessaoPorRequestId(string requestId, RewardBadge badge)
    {
        _concessoesPorRequestId[requestId] = badge;
    }

    public void ConfigurarTema(ThemeConfig config)
    {
        _configuracoesDeTemasId[config.ThemeId] = config;
    }
}

