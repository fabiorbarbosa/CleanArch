using CleanArch.Template.Application.Abstractions.Providers;

namespace CleanArch.Template.Application.Services.Common;

internal sealed class SystemTimeProvider : ITimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
