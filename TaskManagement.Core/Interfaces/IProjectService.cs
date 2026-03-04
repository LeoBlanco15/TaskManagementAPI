using TaskManagement.Core.Entities;
using TaskManagement.Core.Models;

namespace TaskManagement.Core.Interfaces
{
    public interface IProjectService
    {
        Task<Project> CreateProjectAsync(string name, string description, int ownerId, DateTime? startDate, DateTime? endDate);
        Task<Project?> GetProjectByIdAsync(int id);
        Task<IEnumerable<Project>> GetAllProjectsAsync();
        Task<PagedResult<Project>> GetProjectsPagedAsync(ProjectFilterParams filterParams);
        Task<IEnumerable<Project>> GetProjectsByOwnerIdAsync(int ownerId);
        Task<IEnumerable<Project>> GetArchivedProjectsAsync();
        Task<IEnumerable<Project>> GetActiveProjectsAsync();
        Task UpdateProjectAsync(int projectId, string name, string description, DateTime? startDate, DateTime? endDate);
        Task ArchiveProjectAsync(int projectId);
        Task UnarchiveProjectAsync(int projectId);
        Task DeleteProjectAsync(int projectId);
    }
}