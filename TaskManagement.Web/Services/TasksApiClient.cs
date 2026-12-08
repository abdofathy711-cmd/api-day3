using System.Net.Http.Json;
using TaskManagement.Service.DTOs;

namespace TaskManagement.Web.Services;

public class TasksApiClient : ITasksApiClient
{
    private readonly HttpClient _httpClient;

    public TasksApiClient(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<IReadOnlyList<TaskDto>> GetAllAsync(bool? isCompleted, bool sortByDueDate)
    {
        var url = $"api/tasks?sortByDueDate={sortByDueDate}";
        if (isCompleted.HasValue) url += $"&isCompleted={isCompleted.Value}";
        return await _httpClient.GetFromJsonAsync<IReadOnlyList<TaskDto>>(url) ?? [];
    }

    public Task<TaskDto?> GetByIdAsync(int id) =>
        _httpClient.GetFromJsonAsync<TaskDto>($"api/tasks/{id}");

    public async Task<TaskDto?> CreateAsync(CreateTaskDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/tasks", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaskDto>();
    }

    public async Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/tasks/{id}", dto);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaskDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/tasks/{id}");
        return response.IsSuccessStatusCode;
    }
}
