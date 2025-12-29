using System.Net;
using System.Net.Http.Json;
using System.Threading;
using CleanArch.Template.Application.Abstractions.Providers;
using CleanArch.Template.Application.Abstractions.Repositories;
using CleanArch.Template.Domain.Todos;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackExchange.Redis;
using Xunit;

namespace CleanArch.Template.Api.Tests;

public sealed class TodosEndpointsTests
{
    [Fact]
    public async Task Post_ThenGet_ShouldReturnTodo()
    {
        var id = Guid.Parse("5a7b2f0e-34c2-4e78-9d88-f41b9d8e0fd7");
        using var factory = new TodoApiFactory(id);
        using var client = factory.CreateClient();

        var create = await client.PostAsJsonAsync("/todos", new { title = "test" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        var get = await client.GetAsync($"/todos/{id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var payload = await get.Content.ReadAsStringAsync();
        Assert.Contains(id.ToString(), payload, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"title\":\"test\"", payload, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Delete_ShouldInactivateTodo()
    {
        var id = Guid.Parse("d4a1b7f6-4777-4f2d-9d1b-0e06b80ec7a0");
        using var factory = new TodoApiFactory(id);
        using var client = factory.CreateClient();

        var create = await client.PostAsJsonAsync("/todos", new { title = "to-delete" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        var delete = await client.DeleteAsync($"/todos/{id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);

        var get = await client.GetAsync($"/todos/{id}");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Post_WithInvalidTitle_ReturnsBadRequest()
    {
        var id = Guid.NewGuid();
        using var factory = new TodoApiFactory(id);
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/todos", new { title = "ab" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    private sealed class TodoApiFactory(Guid id) : WebApplicationFactory<Program>
    {
        private readonly InMemoryTodoRepository _repo = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ITodoRepository>();
                services.RemoveAll<IIdGenerator>();
                services.RemoveAll<ITimeProvider>();
                services.RemoveAll<IConnectionMultiplexer>();

                services.AddSingleton<ITodoRepository>(_repo);
                services.AddSingleton<IIdGenerator>(new FixedIdGenerator(id));
                services.AddSingleton<ITimeProvider>(new FixedTimeProvider(DateTimeOffset.UtcNow));
            });
        }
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
            => Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.InactivatedAt is null));

        public Task<IReadOnlyList<TodoItem>> ListAsync(CancellationToken ct)
            => Task.FromResult((IReadOnlyList<TodoItem>)_items
                .Where(x => x.InactivatedAt is null)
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
