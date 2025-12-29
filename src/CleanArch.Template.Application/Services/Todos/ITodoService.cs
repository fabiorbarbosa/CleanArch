using CleanArch.Template.Application.Dtos.Todo;
using Simplify.Result.Pattern.Results;

namespace CleanArch.Template.Application.Services.Todos;

public interface ITodoService
{
    Task<Result<TodoDto>> CreateAsync(TodoRequest request, CancellationToken ct);
    Task<Result<TodoDto>> DeleteAsync(Guid id, CancellationToken ct);
    Task<Result<TodoDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<IReadOnlyList<TodoDto>>> ListAsync(CancellationToken ct);
    Task<Result<TodoDto>> MarkDoneAsync(Guid id, CancellationToken ct);
}
