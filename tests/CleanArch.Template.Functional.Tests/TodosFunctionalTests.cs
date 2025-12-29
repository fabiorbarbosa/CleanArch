using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using CleanArch.Template.Application.Dtos.Todo;
using StackExchange.Redis;
using Xunit;

namespace CleanArch.Template.Functional.Tests;

[CollectionDefinition("Functional Api")]
public sealed class FunctionalApiCollection : ICollectionFixture<FunctionalApiFixture> { }

public sealed class FunctionalApiFixture : IAsyncLifetime
{
    private const string RedisContainerName = "cleanarch-functional-redis";
    private const int ApiPort = 5055;
    private readonly string _solutionRoot = DetermineSolutionRoot();
    private Process? _api;
    private HttpClient? _client;
    private int _redisPort = 6379;

    public HttpClient Client => _client ?? throw new InvalidOperationException("Functional API client is not ready.");

    public async Task InitializeAsync()
    {
        await StartRedisAsync();
        StartApi();
        await WaitForApiReadinessAsync();
        _client = new HttpClient { BaseAddress = new Uri($"http://localhost:{ApiPort}") };
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();

        if (_api is not null && !_api.HasExited)
        {
            try
            {
                _api.Kill(entireProcessTree: true);
            }
            catch
            {
                // best effort
            }

            await _api.WaitForExitAsync();
        }

        await RunProcessAsync("docker", $"rm -f {RedisContainerName}", allowNonZero: true);
    }

    public Task ResetDatabaseAsync()
        => RunProcessAsync("docker", $"exec {RedisContainerName} redis-cli FLUSHALL");

    private static string DetermineSolutionRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, ".git")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Unable to locate repository root.");
    }

    private async Task StartRedisAsync()
    {
        await RunProcessAsync("docker", $"rm -f {RedisContainerName}", allowNonZero: true);

        var redisConf = Path.Combine(_solutionRoot, "docker", "redis", "redis.conf");
        var dataDir = Path.Combine(_solutionRoot, "docker", "redis", "functional-data");
        Directory.CreateDirectory(dataDir);

        var args = string.Join(" ", new[]
        {
            "run", "-d",
            $"--name {RedisContainerName}",
            "-p 0:6379",
            $"-v \"{redisConf}\":/usr/local/etc/redis/redis.conf",
            $"-v \"{dataDir}\":/data",
            "redis:7.2-alpine",
            "redis-server", "/usr/local/etc/redis/redis.conf"
        });

        await RunProcessAsync("docker", args);
        var portInfo = await RunProcessInternalAsync("docker", $"port {RedisContainerName} 6379/tcp");
        _redisPort = ParseRedisPort(portInfo);
        await WaitForRedisAsync(_redisPort);
        await RunProcessAsync("docker", $"exec {RedisContainerName} redis-cli FLUSHALL");
    }

    private void StartApi()
    {
        var psi = new ProcessStartInfo("dotnet", "run --project src/CleanArch.Template.Api/CleanArch.Template.Api.csproj --urls http://localhost:" + ApiPort)
        {
            WorkingDirectory = _solutionRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        psi.Environment["Redis__ConnectionString"] = $"localhost:{_redisPort}";
        psi.Environment["ASPNETCORE_ENVIRONMENT"] = "FunctionalTesting";

        _api = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start the API.");
        _api.OutputDataReceived += (_, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                Console.WriteLine("[API] " + e.Data);
            }
        };
        _api.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                Console.WriteLine("[API ERROR] " + e.Data);
            }
        };

        _api.BeginOutputReadLine();
        _api.BeginErrorReadLine();
    }

    private async Task WaitForApiReadinessAsync()
    {
        using var tmp = new HttpClient { BaseAddress = new Uri($"http://localhost:{ApiPort}") };
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

        while (!cts.IsCancellationRequested)
        {
            try
            {
                var response = await tmp.GetAsync("/todos", cts.Token);
                if (response.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch
            {
                // retry
            }

            await Task.Delay(500, cts.Token);
        }

        throw new InvalidOperationException("Timed out waiting for the API to become available.");
    }

    private static async Task WaitForRedisAsync(int port)
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        while (!cts.IsCancellationRequested)
        {
            try
            {
                var mux = await ConnectionMultiplexer.ConnectAsync($"localhost:{port}");
                await mux.GetDatabase().PingAsync();
                await mux.CloseAsync();
                return;
            }
            catch
            {
                await Task.Delay(250, cts.Token);
            }
        }

        throw new InvalidOperationException("Timed out waiting for Redis to be ready.");
    }

    private static int ParseRedisPort(string output)
    {
        var first = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        if (first is null)
        {
            throw new InvalidOperationException("Unable to determine Redis port mapping.");
        }

        var idx = first.LastIndexOf(':');
        if (idx < 0 || !int.TryParse(first[(idx + 1)..], out var port))
        {
            throw new InvalidOperationException("Unable to parse Redis port mapping.");
        }

        return port;
    }

    private static Task RunProcessAsync(string fileName, string arguments, bool allowNonZero = false)
        => RunProcessInternalAsync(fileName, arguments, allowNonZero);

    private static async Task<string> RunProcessInternalAsync(string fileName, string arguments,
        bool allowNonZero = false)
    {
        var psi = new ProcessStartInfo(fileName, arguments)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi) ?? throw new InvalidOperationException($"Unable to start {fileName}.");
        var output = new StringBuilder();
        process.OutputDataReceived += (_, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                output.AppendLine(e.Data);
            }
        };
        process.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                output.AppendLine(e.Data);
            }
        };

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync();

        if (!allowNonZero && process.ExitCode != 0)
        {
            throw new InvalidOperationException($"Command '{fileName} {arguments}' failed: {output}");
        }

        return output.ToString();
    }
}

[Collection("Functional Api")]
public sealed class TodosFunctionalTests
{
    private readonly FunctionalApiFixture _fixture;

    public TodosFunctionalTests(FunctionalApiFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task PostThenGet_ReturnsCreated()
    {
        await _fixture.ResetDatabaseAsync();
        var create = await _fixture.Client.PostAsJsonAsync("/todos", new { title = "functional" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        var created = await create.Content.ReadFromJsonAsync<TodoDto>();
        Assert.NotNull(created);
        Assert.Equal("functional", created!.Title);

        var get = await _fixture.Client.GetAsync($"/todos/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var received = await get.Content.ReadFromJsonAsync<TodoDto>();
        Assert.NotNull(received);
        Assert.Equal(created.Id, received!.Id);
    }

    [Fact]
    public async Task Delete_ShouldInactivateTodo()
    {
        await _fixture.ResetDatabaseAsync();
        var create = await _fixture.Client.PostAsJsonAsync("/todos", new { title = "functional-delete" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        var created = await create.Content.ReadFromJsonAsync<TodoDto>();
        Assert.NotNull(created);

        var delete = await _fixture.Client.DeleteAsync($"/todos/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);

        var get = await _fixture.Client.GetAsync($"/todos/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task List_ShouldReturnActiveItemsOnly()
    {
        await _fixture.ResetDatabaseAsync();

        var create = await _fixture.Client.PostAsJsonAsync("/todos", new { title = "first" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<TodoDto>();
        Assert.NotNull(created);

        var delete = await _fixture.Client.DeleteAsync($"/todos/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);

        var list = await _fixture.Client.GetAsync("/todos");
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);

        var values = await list.Content.ReadFromJsonAsync<IReadOnlyList<TodoDto>>();
        Assert.NotNull(values);
        Assert.Empty(values!);
    }
}
