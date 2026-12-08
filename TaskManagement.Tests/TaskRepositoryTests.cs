using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Infrastructure.Persistence;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Tests;

public class TaskRepositoryTests
{
    private static TaskRepository CreateRepository(out TaskManagementDbContext context)
    {
        var options = new DbContextOptionsBuilder<TaskManagementDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        context = new TaskManagementDbContext(options);
        return new TaskRepository(context);
    }

    [Fact]
    public async Task AddAndGetByIdAsync()
    {
        var repository = CreateRepository(out _);
        var task = await repository.AddAsync(NewTask("Test"));

        var found = await repository.GetByIdAsync(task.Id);

        Assert.NotNull(found);
        Assert.Equal("Test", found.Title);
    }

    [Fact]
    public async Task GetAllFiltersByIsCompleted()
    {
        var repository = CreateRepository(out _);
        await repository.AddAsync(NewTask("Open"));
        await repository.AddAsync(new TaskItem { Title = "Done", IsCompleted = true, CreatedAt = DateTime.UtcNow });

        var result = await repository.GetAllAsync(true);

        Assert.Single(result);
        Assert.True(result[0].IsCompleted);
    }

    [Fact]
    public async Task GetAllSortsByDueDate()
    {
        var repository = CreateRepository(out _);
        await repository.AddAsync(new TaskItem { Title = "Later", DueDate = DateTime.UtcNow.AddDays(5), CreatedAt = DateTime.UtcNow });
        await repository.AddAsync(new TaskItem { Title = "Soon", DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow });

        var result = await repository.GetAllAsync(sortByDueDate: true);

        Assert.Equal("Soon", result[0].Title);
    }

    [Fact]
    public async Task UpdateAsyncUpdatesTask()
    {
        var repository = CreateRepository(out _);
        var task = await repository.AddAsync(NewTask("Old"));

        var updated = await repository.UpdateAsync(new TaskItem { Id = task.Id, Title = "New", IsCompleted = true });

        Assert.NotNull(updated);
        Assert.Equal("New", updated.Title);
        Assert.True(updated.IsCompleted);
    }

    [Fact]
    public async Task DeleteAsyncRemovesTask()
    {
        var repository = CreateRepository(out _);
        var task = await repository.AddAsync(NewTask("Delete me"));

        var deleted = await repository.DeleteAsync(task.Id);

        Assert.True(deleted);
        Assert.Null(await repository.GetByIdAsync(task.Id));
    }

    private static TaskItem NewTask(string title) => new()
    {
        Title = title,
        CreatedAt = DateTime.UtcNow
    };
}
