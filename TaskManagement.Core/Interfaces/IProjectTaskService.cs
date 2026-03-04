using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Models;

namespace TaskManagement.Core.Interfaces
{
    public interface IProjectTaskService
    {
        Task<ProjectTask> CreateTaskAsync(string title, string description, int projectId, int createdById, Priority priority, int? assignedToId, DateTime? dueDate);
        Task<ProjectTask?> GetTaskByIdAsync(int id);
        Task<IEnumerable<ProjectTask>> GetAllTasksAsync();
        Task<PagedResult<ProjectTask>> GetTasksPagedAsync(TaskFilterParams filterParams);
        Task<IEnumerable<ProjectTask>> GetTasksByProjectIdAsync(int projectId);
        Task<IEnumerable<ProjectTask>> GetTasksByAssigneeIdAsync(int assigneeId);
        Task<IEnumerable<ProjectTask>> GetTasksByStatusAsync(CurrentTaskStatus status);
        Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync();
        Task UpdateTaskAsync(int taskId, string title, string description, Priority priority, DateTime? dueDate);
        Task AssignTaskAsync(int taskId, int userId);
        Task UnassignTaskAsync(int taskId);
        Task StartTaskAsync(int taskId);
        Task MoveTaskToReviewAsync(int taskId);
        Task CompleteTaskAsync(int taskId);
        Task CancelTaskAsync(int taskId);
        Task ReopenTaskAsync(int taskId);
        Task DeleteTaskAsync(int taskId);
    }
}