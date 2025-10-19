namespace Gamification.Domain.Policies;

/// <summary>
/// Política pura para cálculo de XP bônus baseado em janelas temporais.
/// Implementa a lógica de bônus integral, reduzido e sem bônus.
/// </summary>
public static class BonusPolicy
{
    /// <summary>
    /// Calcula o XP bônus baseado no momento atual e nas janelas do tema.
    /// </summary>
    public static BonusResult CalcularBonus(
        DateTimeOffset now,
        DateTimeOffset? bonusStartDate,
        DateTimeOffset? bonusFullWeightEndDate,
        DateTimeOffset? bonusFinalDate,
        XpAmount xpFullWeight,
        XpAmount xpReducedWeight)
    {
        // Valida configuração de datas
        ValidarConfiguracao(bonusStartDate, bonusFullWeightEndDate, bonusFinalDate);

        // Se não há datas configuradas, sem bônus
        if (!bonusStartDate.HasValue || !bonusFinalDate.HasValue)
        {
            return new BonusResult(
                XpAmount.Zero,
                "Sem configuração de bônus");
        }

        // Antes da janela de bônus iniciar
        if (now < bonusStartDate.Value)
        {
            return new BonusResult(
                XpAmount.Zero,
                "Fora da janela de bônus (antes do início)");
        }

        // Após o fim da janela de bônus
        if (now > bonusFinalDate.Value)
        {
            return new BonusResult(
                XpAmount.Zero,
                "Fora da janela de bônus (após o término)");
        }

        // Dentro da janela de bônus integral
        if (bonusFullWeightEndDate.HasValue && now <= bonusFullWeightEndDate.Value)
        {
            return new BonusResult(
                xpFullWeight,
                "Janela de bônus integral");
        }

        // Dentro da janela de bônus reduzido
        return new BonusResult(
            xpReducedWeight,
            "Janela de bônus reduzido");
    }

    private static void ValidarConfiguracao(
        DateTimeOffset? bonusStartDate,
        DateTimeOffset? bonusFullWeightEndDate,
        DateTimeOffset? bonusFinalDate)
    {
        if (bonusStartDate.HasValue && bonusFullWeightEndDate.HasValue 
            && bonusStartDate.Value > bonusFullWeightEndDate.Value)
        {
            throw new InvalidConfigurationException(
                "bonusStartDate não pode ser posterior a bonusFullWeightEndDate");
        }

        if (bonusFullWeightEndDate.HasValue && bonusFinalDate.HasValue 
            && bonusFullWeightEndDate.Value > bonusFinalDate.Value)
        {
            throw new InvalidConfigurationException(
                "bonusFullWeightEndDate não pode ser posterior a bonusFinalDate");
        }

        if (bonusStartDate.HasValue && bonusFinalDate.HasValue 
            && bonusStartDate.Value > bonusFinalDate.Value)
        {
            throw new InvalidConfigurationException(
                "bonusStartDate não pode ser posterior a bonusFinalDate");
        }
    }
}

/// <summary>
/// Resultado do cálculo de bônus.
/// </summary>
public record BonusResult(XpAmount Amount, string Justificativa);

