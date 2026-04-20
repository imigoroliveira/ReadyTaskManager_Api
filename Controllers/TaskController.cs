using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ready_taskmanager_API.Models.Requests;
using System.Security.Claims;

namespace ready_taskmanager_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TaskController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Invalid token - userId missing or invalid");

        return userId;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TaskRequest request)
    {
        if (request == null)
            return BadRequest(new { error = "Request inválido" });

        var userId = GetUserId();

        var result = await _taskService.CreateAsync(request, userId);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var tasks = await _taskService.GetAllAsync(userId);

        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();

        var task = await _taskService.GetByIdAsync(id, userId);

        if (task == null)
            return NotFound(new { error = "Task não encontrada" });

        return Ok(task);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TaskRequest request)
    {
        if (request == null)
            return BadRequest(new { error = "Request inválido" });

        var userId = GetUserId();

        var updated = await _taskService.UpdateAsync(id, request, userId);

        if (updated == null)
            return NotFound(new { error = "Task não encontrada" });

        return Ok(updated);
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var deleted = await _taskService.DeleteAsync(id, userId);

        if (!deleted)
            return NotFound(new { error = "Task não encontrada" });

        return Ok(new { message = "Task removida com sucesso" });
    }
}