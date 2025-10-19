namespace Gamification.Domain;

/// <summary>
/// Exceção base para erros de domínio.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message)
    {
    }

    protected DomainException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exceção lançada quando um estudante não é elegível para receber uma badge.
/// </summary>
public class NotEligibleException : DomainException
{
    public NotEligibleException(string reason) 
        : base($"Elegibilidade não satisfeita: {reason}")
    {
    }
}

/// <summary>
/// Exceção lançada quando uma badge já foi concedida.
/// </summary>
public class BadgeAlreadyAwardedException : DomainException
{
    public BadgeAlreadyAwardedException(string studentId, string badgeSlug) 
        : base($"Badge '{badgeSlug}' já foi concedida ao estudante '{studentId}'")
    {
    }
}

/// <summary>
/// Exceção lançada quando há configuração inválida de datas.
/// </summary>
public class InvalidConfigurationException : DomainException
{
    public InvalidConfigurationException(string message) 
        : base($"Configuração inválida: {message}")
    {
    }
}

