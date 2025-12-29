using System.Text.Json;
using CleanArch.Template.Application.Abstractions.Repositories;
using CleanArch.Template.Domain.Todos;
using StackExchange.Redis;

namespace CleanArch.Template.Infrastructure.Todos;

internal sealed class TodoRepository : ITodoRepository
{
    private const string TodoKeyPrefix = "todo:";
    private const string TodoIndexKey = "todos:created";
    private readonly IDatabase _db;
    private readonly Dictionary<Guid, TodoItem> _tracked = new();

    public TodoRepository(IConnectionMultiplexer mux) => _db = mux.GetDatabase();

    public Task<TodoItem> AddAsync(TodoItem item, CancellationToken ct)
    {
        _tracked[item.Id] = item;
        return Task.FromResult(item);
    }

    public async Task<TodoItem?> GetAsync(Guid id, CancellationToken ct)
    {
        var value = await _db.StringGetAsync(TodoKey(id));
        if (value.IsNullOrEmpty)
        {
            return null;
        }

        var record = Deserialize(value);
        if (record is null || record.InactivatedAt is not null)
        {
            return null;
        }

        var item = Map(record);
        _tracked[id] = item;
        return item;
    }

    public async Task<IReadOnlyList<TodoItem>> ListAsync(CancellationToken ct)
    {
        var ids = await _db.SortedSetRangeByRankAsync(TodoIndexKey, order: Order.Descending);
        if (ids.Length == 0)
        {
            return Array.Empty<TodoItem>();
        }

        var keys = ids.Select(x => (RedisKey)TodoKey(x.ToString())).ToArray();
        var values = await _db.StringGetAsync(keys);

        var items = new List<TodoItem>(values.Length);
        foreach (var value in values)
        {
            if (value.IsNullOrEmpty)
            {
                continue;
            }

            var record = Deserialize(value);
            if (record is null || record.InactivatedAt is not null)
            {
                continue;
            }

            items.Add(Map(record));
        }

        return items;
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        if (_tracked.Count == 0)
        {
            return;
        }

        var tasks = new List<Task>(_tracked.Count * 2);
        foreach (var item in _tracked.Values)
        {
            var record = new TodoRedisRecord(
                item.Id,
                item.Title,
                item.IsDone,
                item.CreatedAt,
                item.InactivatedAt);
            var payload = JsonSerializer.Serialize(record);

            tasks.Add(_db.StringSetAsync(TodoKey(item.Id), payload));
            tasks.Add(_db.SortedSetAddAsync(
                TodoIndexKey,
                item.Id.ToString("N"),
                item.CreatedAt.ToUnixTimeMilliseconds()));
        }

        await Task.WhenAll(tasks);
        _tracked.Clear();
    }

    private static TodoRedisRecord? Deserialize(RedisValue value)
        => JsonSerializer.Deserialize<TodoRedisRecord>(value!);

    private static TodoItem Map(TodoRedisRecord record)
    {
        var item = new TodoItem(record.Title, record.Id, record.CreatedAt);
        if (record.IsDone)
        {
            item.MarkDone();
        }

        if (record.InactivatedAt is not null)
        {
            item.Inactivate(record.InactivatedAt.Value);
        }

        return item;
    }

    private static string TodoKey(Guid id) => $"{TodoKeyPrefix}{id:N}";
    private static string TodoKey(string id) => $"{TodoKeyPrefix}{id}";

    private sealed record TodoRedisRecord(
        Guid Id,
        string Title,
        bool IsDone,
        DateTimeOffset CreatedAt,
        DateTimeOffset? InactivatedAt);
}
