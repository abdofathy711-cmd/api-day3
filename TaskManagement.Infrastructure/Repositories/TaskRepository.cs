using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TaskManagementDbContext _context;

    public TaskRepository(TaskManagementDbContext context) => _context = context;

    public async Task<TaskItem> AddAsync(TaskItem taskItem)
    {
        _context.TaskItems.Add(taskItem);
        await _context.SaveChangesAsync();
        return taskItem;
    }

    public async Task<TaskItem?> GetByIdAsync(int id) =>
        await _context.TaskItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<IReadOnlyList<TaskItem>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false)
    {
        IQueryable<TaskItem> query = _context.TaskItems.AsNoTracking();
        if (isCompleted.HasValue)
            query = query.Where(x => x.IsCompleted == isCompleted.Value);
        if (sortByDueDate)
            query = query.OrderBy(x => x.DueDate == null).ThenBy(x => x.DueDate);
        else
            query = query.OrderByDescending(x => x.CreatedAt);

        return await query.ToListAsync();
    }

    public async Task<TaskItem?> UpdateAsync(TaskItem taskItem)
    {
        var existing = await _context.TaskItems.FirstOrDefaultAsync(x => x.Id == taskItem.Id);
        if (existing is null) return null;

        existing.Title = taskItem.Title;
        existing.Description = taskItem.Description;
        existing.IsCompleted = taskItem.IsCompleted;
        existing.DueDate = taskItem.DueDate;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.TaskItems.FirstOrDefaultAsync(x => x.Id == id);
        if (existing is null) return false;
        _context.TaskItems.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
