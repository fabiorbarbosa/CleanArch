using CleanArch.Template.Application.Abstractions.Providers;

namespace CleanArch.Template.Application.Services.Common;

internal sealed class GuidIdGenerator : IIdGenerator
{
    public Guid NewId() => Guid.NewGuid();
}
