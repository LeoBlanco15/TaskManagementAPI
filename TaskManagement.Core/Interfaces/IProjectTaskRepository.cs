using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Models;

namespace TaskManagement.Core.Interfaces
{
    public interface IProjectTaskRepository : IRepository<ProjectTask>
    {
        Task<IEnumerable<ProjectTask>> GetTasksByProjectIdAsync(int projectId);
        Task<IEnumerable<ProjectTask>> GetTasksByAssigneeIdAsync(int assigneeId);
        Task<IEnumerable<ProjectTask>> GetTasksByStatusAsync(CurrentTaskStatus status);
        Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync();
        Task<PagedResult<ProjectTask>> GetTasksPagedAsync(TaskFilterParams filterParams);
    }
}