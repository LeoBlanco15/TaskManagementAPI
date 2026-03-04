namespace TaskManagement.Core.Models
{
    public class ProjectFilterParams : PaginationParams
    {
        public int? OwnerId { get; set; }
        public bool? IsArchived { get; set; }
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; } = "CreatedAt";
        public bool SortDescending { get; set; } = true;
    }
}