namespace Gamification.Domain;

/// <summary>
/// Entidade que representa um log de auditoria de concessão de recompensa.
/// </summary>
public class RewardLog
{
    public Guid Id { get; init; }
    public string StudentId { get; init; }
    public string Source { get; init; }
    public string Action { get; init; }
    public string Details { get; init; }
    public DateTimeOffset Timestamp { get; init; }

    public RewardLog(
        string studentId,
        string source,
        string action,
        string details,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("StudentId não pode ser vazio", nameof(studentId));
        if (string.IsNullOrWhiteSpace(source))
            throw new ArgumentException("Source não pode ser vazio", nameof(source));
        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("Action não pode ser vazio", nameof(action));

        Id = Guid.NewGuid();
        StudentId = studentId;
        Source = source;
        Action = action;
        Details = details;
        Timestamp = timestamp;
    }
}

