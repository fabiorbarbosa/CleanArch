using CleanArch.Template.Application.Dtos.Todo;
using CleanArch.Template.Domain.Todos;
using FluentValidation;
using Simplify.Result.Pattern.Results;
using CleanArch.Template.Application.Abstractions.Providers;
using CleanArch.Template.Application.Abstractions.Repositories;

namespace CleanArch.Template.Application.Services.Todos;

internal sealed class TodoService(
    ITodoRepository repo,
    IValidator<TodoRequest> validator,
    ITimeProvider timeProvider,
    IIdGenerator idGenerator)
    : ITodoService
{
    private readonly ITodoRepository _repo = repo;
    private readonly IValidator<TodoRequest> _validator = validator;
    private readonly ITimeProvider _timeProvider = timeProvider;
    private readonly IIdGenerator _idGenerator = idGenerator;

    public async Task<Result<TodoDto>> CreateAsync(TodoRequest request, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TodoDto>.ValidationError(validation.Errors.Select(x => x.ErrorMessage));
        }

        TodoItem item;
        try
        {
            item = new TodoItem(request.Title, _idGenerator.NewId(), _timeProvider.UtcNow);
        }
        catch (ArgumentException ex)
        {
            return Result<TodoDto>.Failure(ex);
        }

        item = await _repo.AddAsync(item, ct);
        await _repo.SaveChangesAsync(ct);
        return Result<TodoDto>.Success(Map(item));
    }

    public async Task<Result<TodoDto>> DeleteAsync(Guid id, CancellationToken ct)
    {
        var item = await _repo.GetAsync(id, ct);
        if (item is null)
        {
            return Result<TodoDto>.NotFound("Todo not found.");
        }

        item.Inactivate(_timeProvider.UtcNow);
        await _repo.SaveChangesAsync(ct);
        return Result<TodoDto>.Success(Map(item));
    }

    public async Task<Result<TodoDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await _repo.GetAsync(id, ct);
        if (item is null)
        {
            return Result<TodoDto>.NotFound();
        }

        return Result<TodoDto>.Success(Map(item));
    }

    public async Task<Result<IReadOnlyList<TodoDto>>> ListAsync(CancellationToken ct)
    {
        var items = await _repo.ListAsync(ct);
        return Result<IReadOnlyList<TodoDto>>.Success(items.Select(Map).ToList());
    }

    public async Task<Result<TodoDto>> MarkDoneAsync(Guid id, CancellationToken ct)
    {
        var item = await _repo.GetAsync(id, ct);
        if (item is null)
        {
            return Result<TodoDto>.NotFound("Todo not found.");
        }

        item.MarkDone();
        await _repo.SaveChangesAsync(ct);
        return Result<TodoDto>.Success(Map(item));
    }

    private static TodoDto Map(TodoItem x) => new(
        x.Id,
        x.Title,
        x.IsDone,
        x.CreatedAt,
        x.InactivatedAt);
}
