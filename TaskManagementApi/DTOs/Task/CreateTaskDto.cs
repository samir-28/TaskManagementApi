using System.ComponentModel.DataAnnotations;

namespace TaskManagementApi.DTOs.Task
{
    public class CreateTaskDto
    {
        [Required] public string Title { get; set; } = null!;
        public string? Description { get; set; }
    }
}
