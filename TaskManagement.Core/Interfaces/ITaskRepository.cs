using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem> AddAsync(TaskItem taskItem);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<IReadOnlyList<TaskItem>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false);
    Task<TaskItem?> UpdateAsync(TaskItem taskItem);
    Task<bool> DeleteAsync(int id);
}
