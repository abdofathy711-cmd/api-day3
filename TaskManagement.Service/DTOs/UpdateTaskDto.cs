using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Service.DTOs;

public class UpdateTaskDto
{
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
}
