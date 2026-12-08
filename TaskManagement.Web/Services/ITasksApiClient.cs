using TaskManagement.Service.DTOs;

namespace TaskManagement.Web.Services;

public interface ITasksApiClient
{
    Task<IReadOnlyList<TaskDto>> GetAllAsync(bool? isCompleted, bool sortByDueDate);
    Task<TaskDto?> GetByIdAsync(int id);
    Task<TaskDto?> CreateAsync(CreateTaskDto dto);
    Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto dto);
    Task<bool> DeleteAsync(int id);
}
