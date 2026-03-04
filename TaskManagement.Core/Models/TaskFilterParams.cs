using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Models
{
    public class TaskFilterParams : PaginationParams
    {
        public int? ProjectId { get; set; }
        public int? AssignedToId { get; set; }
        public int? CreatedById { get; set; }
        public CurrentTaskStatus? Status { get; set; }
        public Priority? Priority { get; set; }
        public bool? IsOverdue { get; set; }
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; } = "CreatedAt";
        public bool SortDescending { get; set; } = true;
    }
}