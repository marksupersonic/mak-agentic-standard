using Mak.AgentRegistry.Application;
using Mak.AgentRegistry.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Mak.AgentRegistry.Api.Controllers;

[ApiController]
[Route("api/agents")]
public sealed class AgentsController(AgentService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AgentDto>> Create(CreateAgentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var created = await service.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (DuplicateAgentNameException ex) { return Conflict(new ProblemDetails { Title = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = ex.Message }); }
    }

    [HttpGet]
    public Task<IReadOnlyList<AgentDto>> List([FromQuery] AgentStatus? status, CancellationToken cancellationToken) => service.ListAsync(status, cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AgentDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        try { return Ok(await service.GetAsync(id, cancellationToken)); }
        catch (AgentNotFoundException ex) { return NotFound(new ProblemDetails { Title = ex.Message }); }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AgentDto>> Update(Guid id, UpdateAgentRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await service.UpdateAsync(id, request, cancellationToken)); }
        catch (AgentNotFoundException ex) { return NotFound(new ProblemDetails { Title = ex.Message }); }
        catch (DuplicateAgentNameException ex) { return Conflict(new ProblemDetails { Title = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = ex.Message }); }
    }

    [HttpPost("{id:guid}/activate")]
    public Task<ActionResult<AgentDto>> Activate(Guid id, CancellationToken cancellationToken) => Transition(() => service.ActivateAsync(id, cancellationToken));

    [HttpPost("{id:guid}/deactivate")]
    public Task<ActionResult<AgentDto>> Deactivate(Guid id, CancellationToken cancellationToken) => Transition(() => service.DeactivateAsync(id, cancellationToken));

    private static async Task<ActionResult<AgentDto>> Transition(Func<Task<AgentDto>> action)
    {
        try { return new OkObjectResult(await action()); }
        catch (AgentNotFoundException ex) { return new NotFoundObjectResult(new ProblemDetails { Title = ex.Message }); }
        catch (InvalidOperationException ex) { return new ConflictObjectResult(new ProblemDetails { Title = ex.Message }); }
    }
}
