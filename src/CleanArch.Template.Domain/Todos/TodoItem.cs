namespace CleanArch.Template.Domain.Todos;

public sealed class TodoItem
{
    public const int TitleMinLength = 3;
    public const int TitleMaxLength = 100;

    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public bool IsDone { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? InactivatedAt { get; private set; }

    private TodoItem()
    {
        Title = string.Empty;
    }

    public TodoItem(string title, Guid id, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        var normalized = title.Trim();
        if (normalized.Length < TitleMinLength)
        {
            throw new ArgumentException("Title must have at least 3 characters.", nameof(title));
        }

        if (normalized.Length > TitleMaxLength)
        {
            throw new ArgumentException("Title must have at most 100 characters.", nameof(title));
        }

        Title = normalized;
        Id = id;
        CreatedAt = createdAt;
    }

    public void MarkDone() => IsDone = true;

    public void Inactivate(DateTimeOffset inactivatedAt)
    {
        if (InactivatedAt is not null)
        {
            return;
        }

        InactivatedAt = inactivatedAt;
    }
}
