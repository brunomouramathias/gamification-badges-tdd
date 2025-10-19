using Gamification.Domain;
using Gamification.Domain.Ports;
using Gamification.Domain.Tests.Fakes;

namespace Gamification.Domain.Tests;

/// <summary>
/// Testes do AwardBadgeService seguindo TDD.
/// Cobre: concessão básica, elegibilidade, janelas de bônus, atomicidade, auditoria e idempotência.
/// </summary>
public class AwardBadgeServiceTests
{
    private readonly FakeAwardsReadStore _readStore;
    private readonly FakeAwardsWriteStore _writeStore;
    private readonly AwardBadgeService _service;

    public AwardBadgeServiceTests()
    {
        _readStore = new FakeAwardsReadStore();
        _writeStore = new FakeAwardsWriteStore();
        _service = new AwardBadgeService(_readStore, _writeStore);
    }

    #region Concessão Básica

    [Fact]
    public void ConcederBadge_quando_missao_concluida_concede_uma_unica_vez()
    {
        // Arrange (Given)
        var studentId = "student-001";
        var themeId = "theme-poo";
        var missionId = "mission-tdd";
        var badgeSlug = new BadgeSlug("tdd-master");
        var now = DateTimeOffset.UtcNow;

        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        _readStore.ConfigurarTema(new ThemeConfig
        {
            ThemeId = themeId,
            XpFullWeight = new XpAmount(100)
        });

        // Act (When)
        var resultado = _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, now);

        // Assert (Then)
        Assert.True(resultado.IsSuccess);
        Assert.Single(_writeStore.BadgesConcedidas);
        Assert.Equal(studentId, _writeStore.BadgesConcedidas[0].StudentId);
        Assert.Equal(badgeSlug.Value, _writeStore.BadgesConcedidas[0].BadgeSlug.Value);
        Assert.Single(_writeStore.LogsRegistrados);
    }

    [Fact]
    public void RepetirConcessao_da_mesma_badge_para_mesmo_estudante_deve_ser_idempotente()
    {
        // Arrange
        var studentId = "student-001";
        var themeId = "theme-poo";
        var missionId = "mission-tdd";
        var badgeSlug = new BadgeSlug("tdd-master");

        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        _readStore.ConfigurarBadgeConcedida(studentId, themeId, missionId, badgeSlug);
        _readStore.ConfigurarTema(new ThemeConfig { ThemeId = themeId });

        // Act & Assert
        var exception = Assert.Throws<BadgeAlreadyAwardedException>(() =>
            _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, DateTimeOffset.UtcNow));

        Assert.Contains("já foi concedida", exception.Message);
    }

    #endregion

    #region Elegibilidade

    [Fact]
    public void ConcederBadge_sem_concluir_missao_deve_falhar()
    {
        // Arrange
        var studentId = "student-002";
        var themeId = "theme-poo";
        var missionId = "mission-incomplete";
        var badgeSlug = new BadgeSlug("incomplete-badge");

        // Não configurar missão como concluída
        _readStore.ConfigurarTema(new ThemeConfig { ThemeId = themeId });

        // Act & Assert
        var exception = Assert.Throws<NotEligibleException>(() =>
            _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, DateTimeOffset.UtcNow));

        Assert.Contains("Missão não foi concluída", exception.Message);
        Assert.Empty(_writeStore.BadgesConcedidas);
    }

    [Fact]
    public void ConcederBadge_para_tema_inexistente_deve_falhar()
    {
        // Arrange
        var studentId = "student-003";
        var themeId = "theme-inexistente";
        var missionId = "mission-001";
        var badgeSlug = new BadgeSlug("badge-001");

        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        // Não configurar tema

        // Act & Assert
        var exception = Assert.Throws<NotEligibleException>(() =>
            _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, DateTimeOffset.UtcNow));

        Assert.Contains("não encontrada", exception.Message);
        Assert.Empty(_writeStore.BadgesConcedidas);
    }

    #endregion

    #region Janelas de Bônus

    [Fact]
    public void ConcederBadge_ate_bonusFullWeightEndDate_concede_bonus_integral()
    {
        // Arrange (Given)
        var studentId = "student-004";
        var themeId = "theme-poo";
        var missionId = "mission-early";
        var badgeSlug = new BadgeSlug("early-bird");

        var bonusStart = new DateTimeOffset(2025, 10, 1, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 10, 15, 23, 59, 59, TimeSpan.Zero);
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero);
        var now = new DateTimeOffset(2025, 10, 10, 12, 0, 0, TimeSpan.Zero); // Dentro da janela integral

        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        _readStore.ConfigurarTema(new ThemeConfig
        {
            ThemeId = themeId,
            BonusStartDate = bonusStart,
            BonusFullWeightEndDate = bonusFullEnd,
            BonusFinalDate = bonusFinal,
            XpFullWeight = new XpAmount(100),
            XpReducedWeight = new XpAmount(50)
        });

        // Act (When)
        var resultado = _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, now);

        // Assert (Then)
        Assert.True(resultado.IsSuccess);
        Assert.NotNull(resultado.Xp);
        Assert.Equal(100, resultado.Xp!.Amount.Value);
        Assert.Contains("integral", resultado.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Single(_writeStore.XpsConcedidos);
        Assert.Equal(100, _writeStore.XpsConcedidos[0].Amount.Value);
    }

    [Fact]
    public void ConcederBadge_entre_fullWeight_e_finalDate_concede_bonus_reduzido()
    {
        // Arrange (Given)
        var studentId = "student-005";
        var themeId = "theme-poo";
        var missionId = "mission-late";
        var badgeSlug = new BadgeSlug("late-badge");

        var bonusStart = new DateTimeOffset(2025, 10, 1, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 10, 15, 23, 59, 59, TimeSpan.Zero);
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero);
        var now = new DateTimeOffset(2025, 10, 20, 12, 0, 0, TimeSpan.Zero); // Entre full e final

        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        _readStore.ConfigurarTema(new ThemeConfig
        {
            ThemeId = themeId,
            BonusStartDate = bonusStart,
            BonusFullWeightEndDate = bonusFullEnd,
            BonusFinalDate = bonusFinal,
            XpFullWeight = new XpAmount(100),
            XpReducedWeight = new XpAmount(50)
        });

        // Act (When)
        var resultado = _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, now);

        // Assert (Then)
        Assert.True(resultado.IsSuccess);
        Assert.NotNull(resultado.Xp);
        Assert.Equal(50, resultado.Xp!.Amount.Value);
        Assert.Contains("reduzido", resultado.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Single(_writeStore.XpsConcedidos);
        Assert.Equal(50, _writeStore.XpsConcedidos[0].Amount.Value);
    }

    [Fact]
    public void ConcederBadge_apos_bonusFinalDate_nao_concede_bonus_mas_concede_badge()
    {
        // Arrange (Given)
        var studentId = "student-006";
        var themeId = "theme-poo";
        var missionId = "mission-very-late";
        var badgeSlug = new BadgeSlug("very-late-badge");

        var bonusStart = new DateTimeOffset(2025, 10, 1, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 10, 15, 23, 59, 59, TimeSpan.Zero);
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero);
        var now = new DateTimeOffset(2025, 11, 5, 12, 0, 0, TimeSpan.Zero); // Após final

        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        _readStore.ConfigurarTema(new ThemeConfig
        {
            ThemeId = themeId,
            BonusStartDate = bonusStart,
            BonusFullWeightEndDate = bonusFullEnd,
            BonusFinalDate = bonusFinal,
            XpFullWeight = new XpAmount(100),
            XpReducedWeight = new XpAmount(50)
        });

        // Act (When)
        var resultado = _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, now);

        // Assert (Then)
        Assert.True(resultado.IsSuccess);
        Assert.Null(resultado.Xp); // Sem XP
        Assert.Single(_writeStore.BadgesConcedidas); // Badge foi concedida
        Assert.Empty(_writeStore.XpsConcedidos); // Mas sem XP
    }

    #endregion

    #region Atomicidade e Auditoria

    [Fact]
    public void ConcederBadge_falha_na_gravacao_nao_deve_gerar_efeitos_parciais()
    {
        // Arrange
        var studentId = "student-007";
        var themeId = "theme-poo";
        var missionId = "mission-fail";
        var badgeSlug = new BadgeSlug("fail-badge");

        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        _readStore.ConfigurarTema(new ThemeConfig
        {
            ThemeId = themeId,
            XpFullWeight = new XpAmount(100)
        });

        _writeStore.SimularFalha = true;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, DateTimeOffset.UtcNow));

        // Verificar que nada foi gravado (atomicidade)
        Assert.Empty(_writeStore.BadgesConcedidas);
        Assert.Empty(_writeStore.XpsConcedidos);
        Assert.Empty(_writeStore.LogsRegistrados);
    }

    [Fact]
    public void ConcederBadge_registra_auditoria_com_contexto_da_acao()
    {
        // Arrange
        var studentId = "student-008";
        var themeId = "theme-poo";
        var missionId = "mission-audit";
        var badgeSlug = new BadgeSlug("audit-badge");
        var now = DateTimeOffset.UtcNow;

        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        _readStore.ConfigurarTema(new ThemeConfig
        {
            ThemeId = themeId,
            XpFullWeight = new XpAmount(75)
        });

        // Act
        var resultado = _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, now);

        // Assert
        Assert.True(resultado.IsSuccess);
        Assert.Single(_writeStore.LogsRegistrados);

        var log = _writeStore.LogsRegistrados[0];
        Assert.Equal(studentId, log.StudentId);
        Assert.Equal("mission_completion", log.Source);
        Assert.Equal("award_badge", log.Action);
        Assert.Contains(badgeSlug.Value, log.Details);
    }

    #endregion

    #region Idempotência

    [Fact]
    public void ConcederBadge_requisicao_repetida_com_requestId_igual_nao_duplica()
    {
        // Arrange
        var studentId = "student-009";
        var themeId = "theme-poo";
        var missionId = "mission-idem";
        var badgeSlug = new BadgeSlug("idem-badge");
        var requestId = "req-12345";
        var now = DateTimeOffset.UtcNow;

        var badgeExistente = new RewardBadge(studentId, themeId, missionId, badgeSlug, now, requestId);
        _readStore.ConfigurarConcessaoPorRequestId(requestId, badgeExistente);
        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        _readStore.ConfigurarTema(new ThemeConfig { ThemeId = themeId });

        // Act
        var resultado = _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, now, requestId);

        // Assert
        Assert.True(resultado.IsSuccess);
        Assert.Contains("requestId duplicado", resultado.Message);
        Assert.Empty(_writeStore.BadgesConcedidas); // Não gravou novamente
    }

    [Fact]
    public void ConcederBadge_requisicao_sem_requestId_usa_chave_natural_para_evitar_duplicacao()
    {
        // Arrange
        var studentId = "student-010";
        var themeId = "theme-poo";
        var missionId = "mission-natural";
        var badgeSlug = new BadgeSlug("natural-badge");

        _readStore.ConfigurarMissaoConcluida(studentId, missionId);
        _readStore.ConfigurarBadgeConcedida(studentId, themeId, missionId, badgeSlug);
        _readStore.ConfigurarTema(new ThemeConfig { ThemeId = themeId });

        // Act & Assert
        var exception = Assert.Throws<BadgeAlreadyAwardedException>(() =>
            _service.ConcederBadge(studentId, themeId, missionId, badgeSlug, DateTimeOffset.UtcNow));

        Assert.Contains("já foi concedida", exception.Message);
    }

    #endregion

    #region Navegabilidade Mínima / Design por Intenção

    [Fact]
    public void API_de_dominio_nao_expoe_setters_perigosos_para_manipular_recompensas()
    {
        // Arrange
        var badge = new RewardBadge(
            "student-999",
            "theme-999",
            "mission-999",
            new BadgeSlug("test-badge"),
            DateTimeOffset.UtcNow);

        // Assert - Verificar que propriedades críticas têm apenas init (imutável após construção)
        var studentIdProperty = typeof(RewardBadge).GetProperty(nameof(RewardBadge.StudentId));
        var badgeSlugProperty = typeof(RewardBadge).GetProperty(nameof(RewardBadge.BadgeSlug));

        Assert.NotNull(studentIdProperty);
        Assert.NotNull(badgeSlugProperty);
        
        // As propriedades devem ter um setter, mas ser init-only (somente na inicialização)
        Assert.NotNull(studentIdProperty!.SetMethod);
        Assert.NotNull(badgeSlugProperty!.SetMethod);
        
        // Verificar que os setters são init-only (modificadores requeridos)
        Assert.True(studentIdProperty.SetMethod.ReturnParameter.GetRequiredCustomModifiers().Length > 0 
                    || !studentIdProperty.SetMethod.IsPublic,
                    "StudentId deveria ser init-only ou privado");
        
        // As propriedades devem ser read-only após construção (teste prático)
        Assert.Equal("student-999", badge.StudentId);
        
        // Não é possível modificar badge.StudentId fora da inicialização (garantido pelo compilador)
    }

    #endregion
}

