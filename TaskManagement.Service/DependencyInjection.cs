using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Service.Interfaces;
using TaskManagement.Service.Services;

namespace TaskManagement.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddTaskService(this IServiceCollection services)
    {
        services.AddScoped<ITaskService, Services.TaskService>();
        return services;
    }
}
