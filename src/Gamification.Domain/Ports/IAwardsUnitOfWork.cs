namespace Gamification.Domain.Ports;

/// <summary>
/// Port para controle de transações.
/// Permite agrupar múltiplas operações em uma transação atômica.
/// </summary>
public interface IAwardsUnitOfWork : IDisposable
{
    /// <summary>
    /// Inicia uma nova transação.
    /// </summary>
    void BeginTransaction();

    /// <summary>
    /// Confirma a transação atual.
    /// </summary>
    void Commit();

    /// <summary>
    /// Reverte a transação atual.
    /// </summary>
    void Rollback();
}

