using Microsoft.Extensions.Logging;
using TaskManagement.Core.Constants;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Models;

namespace TaskManagement.Infrastructure.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<ProjectService> _logger;

        public ProjectService(
            IProjectRepository projectRepository,
            IUserRepository userRepository,
            ILogger<ProjectService> logger)
        {
            _projectRepository = projectRepository;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<Project> CreateProjectAsync(string name, string description, int ownerId, DateTime? startDate, DateTime? endDate)
        {
            _logger.LogInformation("Creating project: {Name} for owner: {OwnerId}", name, ownerId);

            var owner = await _userRepository.GetByIdAsync(ownerId);
            if (owner == null)
            {
                _logger.LogWarning("Owner not found: {OwnerId}", ownerId);
                throw new NotFoundException(ErrorMessages.OwnerNotFound);
            }

            var project = Project.Create(name, description, ownerId, startDate, endDate);
            await _projectRepository.AddAsync(project);

            _logger.LogInformation("Project created successfully: {ProjectId}", project.Id);

            // Reload to get navigation properties
            return (await _projectRepository.GetByIdAsync(project.Id))!;
        }

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            _logger.LogInformation("Fetching project: {ProjectId}", id);
            return await _projectRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            _logger.LogInformation("Fetching all projects");
            return await _projectRepository.GetAllAsync();
        }

        public async Task<PagedResult<Project>> GetProjectsPagedAsync(ProjectFilterParams filterParams)
        {
            _logger.LogInformation("Fetching paged projects - Page: {Page}, Size: {Size}",
                filterParams.PageNumber, filterParams.PageSize);
            return await _projectRepository.GetProjectsPagedAsync(filterParams);
        }

        public async Task<IEnumerable<Project>> GetProjectsByOwnerIdAsync(int ownerId)
        {
            _logger.LogInformation("Fetching projects for owner: {OwnerId}", ownerId);
            return await _projectRepository.GetProjectsByOwnerIdAsync(ownerId);
        }

        public async Task<IEnumerable<Project>> GetArchivedProjectsAsync()
        {
            _logger.LogInformation("Fetching archived projects");
            return await _projectRepository.GetArchivedProjectsAsync();
        }

        public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
        {
            _logger.LogInformation("Fetching active projects");
            return await _projectRepository.GetActiveProjectsAsync();
        }

        public async Task UpdateProjectAsync(int projectId, string name, string description, DateTime? startDate, DateTime? endDate)
        {
            _logger.LogInformation("Updating project: {ProjectId}", projectId);

            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                _logger.LogWarning("Project not found: {ProjectId}", projectId);
                throw new NotFoundException(ErrorMessages.ProjectNotFound);
            }

            project.UpdateDetails(name, description);
            project.UpdateDates(startDate, endDate);

            await _projectRepository.UpdateAsync(project);
            _logger.LogInformation("Project updated successfully: {ProjectId}", projectId);
        }

        public async Task ArchiveProjectAsync(int projectId)
        {
            _logger.LogInformation("Archiving project: {ProjectId}", projectId);

            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                _logger.LogWarning("Project not found: {ProjectId}", projectId);
                throw new NotFoundException(ErrorMessages.ProjectNotFound);
            }

            project.Archive();
            await _projectRepository.UpdateAsync(project);
            _logger.LogInformation("Project archived successfully: {ProjectId}", projectId);
        }

        public async Task UnarchiveProjectAsync(int projectId)
        {
            _logger.LogInformation("Unarchiving project: {ProjectId}", projectId);

            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                _logger.LogWarning("Project not found: {ProjectId}", projectId);
                throw new NotFoundException(ErrorMessages.ProjectNotFound);
            }

            project.Unarchive();
            await _projectRepository.UpdateAsync(project);
            _logger.LogInformation("Project unarchived successfully: {ProjectId}", projectId);
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            _logger.LogInformation("Deleting project: {ProjectId}", projectId);

            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                _logger.LogWarning("Project not found: {ProjectId}", projectId);
                throw new NotFoundException(ErrorMessages.ProjectNotFound);
            }

            await _projectRepository.DeleteAsync(project);
            _logger.LogInformation("Project deleted successfully: {ProjectId}", projectId);
        }
    }
}