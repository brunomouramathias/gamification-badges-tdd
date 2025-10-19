namespace Gamification.Domain;

/// <summary>
/// Entidade que representa uma Badge (insígnia) do sistema.
/// </summary>
public class Badge
{
    public BadgeSlug Slug { get; init; }
    public string Title { get; init; }
    public string? Description { get; init; }

    public Badge(BadgeSlug slug, string title, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Título da badge não pode ser vazio", nameof(title));

        Slug = slug;
        Title = title;
        Description = description;
    }

    public override string ToString() => $"{Title} ({Slug})";
}

