using TaskManagement.Service.DTOs;

namespace TaskManagement.Service.Interfaces;

public interface ITaskService
{
    Task<TaskDto> CreateAsync(CreateTaskDto dto);
    Task<IReadOnlyList<TaskDto>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false);
    Task<TaskDto?> GetByIdAsync(int id);
    Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto dto);
    Task<bool> DeleteAsync(int id);
}
