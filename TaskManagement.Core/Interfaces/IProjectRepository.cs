using TaskManagement.Core.Entities;
using TaskManagement.Core.Models;

namespace TaskManagement.Core.Interfaces
{
    public interface IProjectRepository : IRepository<Project>
    {
        Task<IEnumerable<Project>> GetProjectsByOwnerIdAsync(int ownerId);
        Task<IEnumerable<Project>> GetArchivedProjectsAsync();
        Task<IEnumerable<Project>> GetActiveProjectsAsync();
        Task<PagedResult<Project>> GetProjectsPagedAsync(ProjectFilterParams filterParams);
    }
}