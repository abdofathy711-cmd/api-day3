using Microsoft.AspNetCore.Mvc;
using TaskManagement.Service.DTOs;
using TaskManagement.Service.Exceptions;
using TaskManagement.Service.Interfaces;

namespace TaskManagement.Web.Controllers;

[ApiController]
[Route("api/tasks")]
[Produces("application/json")]
public class TasksApiController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksApiController(ITaskService taskService) => _taskService = taskService;

    /// <summary>Gets tasks, optionally filtered and sorted.</summary>
    /// <param name="isCompleted">Optional completed-status filter.</param>
    /// <param name="sortByDueDate">Sort tasks by due date when true.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TaskDto>>> GetAll([FromQuery] bool? isCompleted, [FromQuery] bool sortByDueDate = false) =>
        Ok(await _taskService.GetAllAsync(isCompleted, sortByDueDate));

    /// <summary>Gets a task by identifier.</summary>
    /// <param name="id">Task identifier.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>Creates a task.</summary>
    /// <param name="dto">Task values.</param>
    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskDto dto)
    {
        try
        {
            var created = await _taskService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (TaskValidationException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    /// <summary>Updates an existing task.</summary>
    /// <param name="id">Task identifier.</param>
    /// <param name="dto">Updated task values.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        try
        {
            var updated = await _taskService.UpdateAsync(id, dto);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (TaskValidationException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    /// <summary>Deletes a task.</summary>
    /// <param name="id">Task identifier.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _taskService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
