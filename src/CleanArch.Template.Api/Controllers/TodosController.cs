using CleanArch.Template.Application.Dtos.Todo;
using CleanArch.Template.Application.Services.Todos;
using Microsoft.AspNetCore.Mvc;
using Simplify.Result.Pattern.Extensions;
using Simplify.Result.Pattern.Results;

namespace CleanArch.Template.Api.Controllers;

[ApiController]
[Route("todos")]
public class TodosController(ITodoService service) : ControllerBase
{
    private readonly ITodoService _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TodoRequest req, CancellationToken ct)
    {
        var result = await _service.CreateAsync(req, ct);
        if (result.IsSuccess && result.Value is not null)
        {
            return Result<TodoDto>
                .Created(result.Value, nameof(Create), new { id = result.Value.Id })
                .ToObjectResult();
        }

        return result.ToObjectResult();
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var result = await _service.ListAsync(ct);
        return result.ToObjectResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _service.GetAsync(id, ct);
        return result.ToObjectResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        return result.ToObjectResult();
    }

    [HttpPut("{id:guid}/done")]
    public async Task<IActionResult> MarkDone([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _service.MarkDoneAsync(id, ct);
        return result.ToObjectResult();
    }
}
