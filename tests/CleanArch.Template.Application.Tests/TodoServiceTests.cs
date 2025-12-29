using CleanArch.Template.Application.Abstractions.Providers;
using CleanArch.Template.Application.Abstractions.Repositories;
using CleanArch.Template.Application.Dtos.Todo;
using CleanArch.Template.Application.Services.Todos;
using CleanArch.Template.Application.Validation.Todo;
using CleanArch.Template.Domain.Todos;
using Simplify.Result.Pattern.Enums;
using Xunit;

namespace CleanArch.Template.Application.Tests;

public sealed class TodoServiceTests
{
    [Fact]
    public async Task Create_ThenList_ShouldReturnItem()
    {
        var now = DateTimeOffset.UtcNow;
        var id = Guid.NewGuid();
        var repo = new InMemoryTodoRepository();
        var validator = new TodoRequestValidator();
        var timeProvider = new FixedTimeProvider(now);
        var idGenerator = new FixedIdGenerator(id);
        var svc = new TodoService(repo, validator, timeProvider, idGenerator);

        var create = await svc.CreateAsync(new TodoRequest("test"), CancellationToken.None);
        var list = await svc.ListAsync(CancellationToken.None);

        Assert.True(create.IsSuccess);
        Assert.NotNull(create.Value);
        Assert.Equal("test", create.Value!.Title);
        Assert.True(list.IsSuccess);
        Assert.NotNull(list.Value);
        Assert.Single(list.Value!);
        Assert.Equal("test", list.Value![0].Title);
    }

    [Fact]
    public async Task Create_WithInvalidTitle_ShouldThrow()
    {
        var repo = new InMemoryTodoRepository();
        var validator = new TodoRequestValidator();
        var timeProvider = new FixedTimeProvider(DateTimeOffset.UtcNow);
        var idGenerator = new FixedIdGenerator(Guid.NewGuid());
        var svc = new TodoService(repo, validator, timeProvider, idGenerator);

        var result = await svc.CreateAsync(new TodoRequest("ab"), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultType.Validation, result.Type);
        Assert.NotNull(result.Errors);
    }

    private sealed class InMemoryTodoRepository : ITodoRepository
    {
        private readonly List<TodoItem> _items = new();

        public Task<TodoItem> AddAsync(TodoItem item, CancellationToken ct)
        {
            _items.Add(item);
            return Task.FromResult(item);
        }

        public Task<TodoItem?> GetAsync(Guid id, CancellationToken ct)
            => Task.FromResult(_items.FirstOrDefault(x => x.Id == id));

        public Task<IReadOnlyList<TodoItem>> ListAsync(CancellationToken ct)
            => Task.FromResult((IReadOnlyList<TodoItem>)_items
                .OrderByDescending(x => x.CreatedAt)
                .ToList());

        public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : ITimeProvider
    {
        public DateTimeOffset UtcNow => now;
    }

    private sealed class FixedIdGenerator(Guid id) : IIdGenerator
    {
        public Guid NewId() => id;
    }
}
