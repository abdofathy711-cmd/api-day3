using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Service.DTOs;
using TaskManagement.Service.Exceptions;
using TaskManagement.Service.Interfaces;

namespace TaskManagement.Service.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository) => _repository = repository;

    public async Task<TaskDto> CreateAsync(CreateTaskDto dto)
    {
        Validate(dto.Title, dto.Description, dto.DueDate);
        var entity = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            IsCompleted = dto.IsCompleted,
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow
        };
        return ToDto(await _repository.AddAsync(entity));
    }

    public async Task<IReadOnlyList<TaskDto>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false)
    {
        var items = await _repository.GetAllAsync(isCompleted, sortByDueDate);
        return items.Select(ToDto).ToList();
    }

    public async Task<TaskDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null ? null : ToDto(item);
    }

    public async Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto dto)
    {
        Validate(dto.Title, dto.Description, dto.DueDate);
        var item = new TaskItem
        {
            Id = id,
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            IsCompleted = dto.IsCompleted,
            DueDate = dto.DueDate
        };
        var updated = await _repository.UpdateAsync(item);
        return updated is null ? null : ToDto(updated);
    }

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);

    private static void Validate(string title, string? description, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new TaskValidationException("Title is required.");
        if (title.Trim().Length > 100)
            throw new TaskValidationException("Title cannot exceed 100 characters.");
        if (description?.Length > 500)
            throw new TaskValidationException("Description cannot exceed 500 characters.");
        if (dueDate.HasValue && dueDate.Value <= DateTime.UtcNow)
            throw new TaskValidationException("Due date must be in the future.");
    }

    private static TaskDto ToDto(TaskItem item) => new()
    {
        Id = item.Id,
        Title = item.Title,
        Description = item.Description,
        IsCompleted = item.IsCompleted,
        CreatedAt = item.CreatedAt,
        DueDate = item.DueDate
    };
}
