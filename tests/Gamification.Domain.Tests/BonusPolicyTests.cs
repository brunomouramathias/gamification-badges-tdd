using Gamification.Domain;
using Gamification.Domain.Policies;

namespace Gamification.Domain.Tests;

/// <summary>
/// Testes da BonusPolicy (política pura de cálculo de bônus).
/// Cobre casos de janelas temporais e validações de configuração.
/// </summary>
public class BonusPolicyTests
{
    [Fact]
    public void CalcularBonus_dentro_da_janela_integral_retorna_xp_full()
    {
        // Arrange
        var bonusStart = new DateTimeOffset(2025, 10, 1, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 10, 15, 23, 59, 59, TimeSpan.Zero);
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero);
        var now = new DateTimeOffset(2025, 10, 10, 12, 0, 0, TimeSpan.Zero);
        var xpFull = new XpAmount(100);
        var xpReduced = new XpAmount(50);

        // Act
        var resultado = BonusPolicy.CalcularBonus(
            now, bonusStart, bonusFullEnd, bonusFinal, xpFull, xpReduced);

        // Assert
        Assert.Equal(100, resultado.Amount.Value);
        Assert.Contains("integral", resultado.Justificativa, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CalcularBonus_dentro_da_janela_reduzida_retorna_xp_reduced()
    {
        // Arrange
        var bonusStart = new DateTimeOffset(2025, 10, 1, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 10, 15, 23, 59, 59, TimeSpan.Zero);
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero);
        var now = new DateTimeOffset(2025, 10, 20, 12, 0, 0, TimeSpan.Zero);
        var xpFull = new XpAmount(100);
        var xpReduced = new XpAmount(50);

        // Act
        var resultado = BonusPolicy.CalcularBonus(
            now, bonusStart, bonusFullEnd, bonusFinal, xpFull, xpReduced);

        // Assert
        Assert.Equal(50, resultado.Amount.Value);
        Assert.Contains("reduzido", resultado.Justificativa, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CalcularBonus_fora_da_janela_apos_fim_retorna_zero()
    {
        // Arrange
        var bonusStart = new DateTimeOffset(2025, 10, 1, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 10, 15, 23, 59, 59, TimeSpan.Zero);
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero);
        var now = new DateTimeOffset(2025, 11, 5, 12, 0, 0, TimeSpan.Zero);
        var xpFull = new XpAmount(100);
        var xpReduced = new XpAmount(50);

        // Act
        var resultado = BonusPolicy.CalcularBonus(
            now, bonusStart, bonusFullEnd, bonusFinal, xpFull, xpReduced);

        // Assert
        Assert.Equal(0, resultado.Amount.Value);
        Assert.Contains("após o término", resultado.Justificativa);
    }

    [Fact]
    public void CalcularBonus_antes_do_inicio_retorna_zero()
    {
        // Arrange
        var bonusStart = new DateTimeOffset(2025, 10, 1, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 10, 15, 23, 59, 59, TimeSpan.Zero);
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero);
        var now = new DateTimeOffset(2025, 9, 25, 12, 0, 0, TimeSpan.Zero);
        var xpFull = new XpAmount(100);
        var xpReduced = new XpAmount(50);

        // Act
        var resultado = BonusPolicy.CalcularBonus(
            now, bonusStart, bonusFullEnd, bonusFinal, xpFull, xpReduced);

        // Assert
        Assert.Equal(0, resultado.Amount.Value);
        Assert.Contains("antes do início", resultado.Justificativa);
    }

    [Fact]
    public void CalcularBonus_sem_configuracao_de_datas_retorna_zero()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var xpFull = new XpAmount(100);
        var xpReduced = new XpAmount(50);

        // Act
        var resultado = BonusPolicy.CalcularBonus(
            now, null, null, null, xpFull, xpReduced);

        // Assert
        Assert.Equal(0, resultado.Amount.Value);
        Assert.Contains("Sem configuração", resultado.Justificativa);
    }

    [Fact]
    public void CalcularBonus_com_datas_inconsistentes_start_maior_que_full_lanca_excecao()
    {
        // Arrange
        var bonusStart = new DateTimeOffset(2025, 10, 20, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 10, 10, 0, 0, 0, TimeSpan.Zero); // Antes de start
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero);
        var now = DateTimeOffset.UtcNow;
        var xpFull = new XpAmount(100);
        var xpReduced = new XpAmount(50);

        // Act & Assert
        var exception = Assert.Throws<InvalidConfigurationException>(() =>
            BonusPolicy.CalcularBonus(now, bonusStart, bonusFullEnd, bonusFinal, xpFull, xpReduced));

        Assert.Contains("bonusStartDate não pode ser posterior", exception.Message);
    }

    [Fact]
    public void CalcularBonus_com_datas_inconsistentes_full_maior_que_final_lanca_excecao()
    {
        // Arrange
        var bonusStart = new DateTimeOffset(2025, 10, 1, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 11, 5, 0, 0, 0, TimeSpan.Zero);
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero); // Antes de full
        var now = DateTimeOffset.UtcNow;
        var xpFull = new XpAmount(100);
        var xpReduced = new XpAmount(50);

        // Act & Assert
        var exception = Assert.Throws<InvalidConfigurationException>(() =>
            BonusPolicy.CalcularBonus(now, bonusStart, bonusFullEnd, bonusFinal, xpFull, xpReduced));

        Assert.Contains("bonusFullWeightEndDate não pode ser posterior", exception.Message);
    }

    [Fact]
    public void CalcularBonus_exatamente_no_limite_da_janela_integral_concede_bonus_integral()
    {
        // Arrange (no último segundo da janela integral)
        var bonusStart = new DateTimeOffset(2025, 10, 1, 0, 0, 0, TimeSpan.Zero);
        var bonusFullEnd = new DateTimeOffset(2025, 10, 15, 23, 59, 59, TimeSpan.Zero);
        var bonusFinal = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero);
        var now = bonusFullEnd; // Exatamente no limite
        var xpFull = new XpAmount(100);
        var xpReduced = new XpAmount(50);

        // Act
        var resultado = BonusPolicy.CalcularBonus(
            now, bonusStart, bonusFullEnd, bonusFinal, xpFull, xpReduced);

        // Assert
        Assert.Equal(100, resultado.Amount.Value);
        Assert.Contains("integral", resultado.Justificativa, StringComparison.OrdinalIgnoreCase);
    }
}

