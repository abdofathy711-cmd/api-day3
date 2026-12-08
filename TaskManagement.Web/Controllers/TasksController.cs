using Microsoft.AspNetCore.Mvc;
using TaskManagement.Service.DTOs;
using TaskManagement.Web.Services;

namespace TaskManagement.Web.Controllers;

public class TasksController : Controller
{
    private readonly ITasksApiClient _apiClient;

    public TasksController(ITasksApiClient apiClient) => _apiClient = apiClient;

    [HttpGet]
    public async Task<IActionResult> Index(bool? isCompleted, bool sortByDueDate = false)
    {
        var tasks = await _apiClient.GetAllAsync(isCompleted, sortByDueDate);
        ViewBag.IsCompleted = isCompleted;
        ViewBag.SortByDueDate = sortByDueDate;
        return View(tasks);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateTaskDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await _apiClient.CreateAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _apiClient.GetByIdAsync(id);
        if (task is null) return NotFound();
        return View(new UpdateTaskDto
        {
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            DueDate = task.DueDate
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateTaskDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        var updated = await _apiClient.UpdateAsync(id, dto);
        if (updated is null) return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _apiClient.GetByIdAsync(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _apiClient.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
