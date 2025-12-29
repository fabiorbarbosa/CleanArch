namespace CleanArch.Template.Application.Abstractions.Providers;

public interface ITimeProvider
{
    DateTimeOffset UtcNow { get; }
}
