using Mak.AgentStudio.Application;
using Mak.AgentStudio.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Mak.AgentStudio.Api.Controllers;

public sealed record CreateProjectRequest(string Name, string Description);
public sealed record CreateExecutionRequest(Guid ProjectId, string Workflow, Guid AgentId, IReadOnlyList<string> Stages);
public sealed record ApproveExecutionRequest(string Actor);

[ApiController]
[Route("api/studio")]
public sealed class StudioController(StudioService service) : ControllerBase
{
    [HttpPost("projects")]
    public async Task<ActionResult<Project>> CreateProject(CreateProjectRequest request, CancellationToken cancellationToken)
    {
        try { return Created("api/studio/projects", await service.CreateProjectAsync(request.Name, request.Description, cancellationToken)); }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = ex.Message }); }
    }

    [HttpPost("executions")]
    public async Task<ActionResult<AgentStudioExecution>> CreateExecution(CreateExecutionRequest request, CancellationToken cancellationToken)
    {
        try { return Created("api/studio/executions", await service.CreateExecutionAsync(request.ProjectId, request.Workflow, request.AgentId, request.Stages, cancellationToken)); }
        catch (ProjectNotFoundException ex) { return NotFound(new ProblemDetails { Title = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = ex.Message }); }
    }

    [HttpPost("executions/{id:guid}/approve")]
    public async Task<ActionResult<AgentStudioExecution>> Approve(Guid id, ApproveExecutionRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await service.ApproveExecutionAsync(id, request.Actor, cancellationToken)); }
        catch (ExecutionNotFoundException ex) { return NotFound(new ProblemDetails { Title = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new ProblemDetails { Title = ex.Message }); }
    }

    [HttpGet("executions/{id:guid}")]
    public async Task<ActionResult<AgentStudioExecution>> Get(Guid id, CancellationToken cancellationToken)
    {
        try { return Ok(await service.GetExecutionAsync(id, cancellationToken)); }
        catch (ExecutionNotFoundException ex) { return NotFound(new ProblemDetails { Title = ex.Message }); }
    }

    [HttpPost("executions/{id:guid}/run")]
    public async Task<ActionResult<AgentStudioExecution>> Run(Guid id, CancellationToken cancellationToken)
    {
        try { return Ok(await service.RunExecutionAsync(id, cancellationToken)); }
        catch (ExecutionNotFoundException ex) { return NotFound(new ProblemDetails { Title = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new ProblemDetails { Title = ex.Message }); }
    }
}
