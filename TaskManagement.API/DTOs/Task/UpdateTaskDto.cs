using TaskManagement.Core.Enums;

namespace TaskManagement.API.DTOs.Task
{
    public class UpdateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Priority Priority { get; set; }
        public DateTime? DueDate { get; set; }
    }
}