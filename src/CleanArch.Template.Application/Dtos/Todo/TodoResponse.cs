namespace CleanArch.Template.Application.Dtos.Todo;

public sealed record TodoDto(
    Guid Id,
    string Title,
    bool IsDone,
    DateTimeOffset CreatedAt,
    DateTimeOffset? InactivatedAt);
