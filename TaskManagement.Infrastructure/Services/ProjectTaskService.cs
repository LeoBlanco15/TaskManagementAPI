using Microsoft.Extensions.Logging;
using TaskManagement.Core.Constants;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Models;

namespace TaskManagement.Infrastructure.Services
{
    public class ProjectTaskService : IProjectTaskService
    {
        private readonly IProjectTaskRepository _taskRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<ProjectTaskService> _logger;

        public ProjectTaskService(
            IProjectTaskRepository taskRepository,
            IProjectRepository projectRepository,
            IUserRepository userRepository,
            ILogger<ProjectTaskService> logger)
        {
            _taskRepository = taskRepository;
            _projectRepository = projectRepository;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<ProjectTask> CreateTaskAsync(string title, string description, int projectId, int createdById, Priority priority, int? assignedToId, DateTime? dueDate)
        {
            _logger.LogInformation("Creating task: {Title} for project: {ProjectId}", title, projectId);

            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                _logger.LogWarning("Project not found: {ProjectId}", projectId);
                throw new NotFoundException(ErrorMessages.ProjectNotFound);
            }

            var creator = await _userRepository.GetByIdAsync(createdById);
            if (creator == null)
            {
                _logger.LogWarning("Creator not found: {CreatorId}", createdById);
                throw new NotFoundException(ErrorMessages.CreatorNotFound);
            }

            if (assignedToId.HasValue)
            {
                var assignee = await _userRepository.GetByIdAsync(assignedToId.Value);
                if (assignee == null)
                {
                    _logger.LogWarning("Assignee not found: {AssigneeId}", assignedToId);
                    throw new NotFoundException(ErrorMessages.AssigneeNotFound);
                }
            }

            var task = ProjectTask.Create(title, description, projectId, createdById, priority, dueDate);

            if (assignedToId.HasValue)
            {
                task.Assign(assignedToId.Value);
            }

            await _taskRepository.AddAsync(task);
            _logger.LogInformation("Task created successfully: {TaskId}", task.Id);

            // Reload to get navigation properties
            return (await _taskRepository.GetByIdAsync(task.Id))!;
        }

        public async Task<ProjectTask?> GetTaskByIdAsync(int id)
        {
            _logger.LogInformation("Fetching task: {TaskId}", id);
            return await _taskRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<ProjectTask>> GetAllTasksAsync()
        {
            _logger.LogInformation("Fetching all tasks");
            return await _taskRepository.GetAllAsync();
        }

        public async Task<PagedResult<ProjectTask>> GetTasksPagedAsync(TaskFilterParams filterParams)
        {
            _logger.LogInformation("Fetching paged tasks - Page: {Page}, Size: {Size}",
                filterParams.PageNumber, filterParams.PageSize);
            return await _taskRepository.GetTasksPagedAsync(filterParams);
        }

        public async Task<IEnumerable<ProjectTask>> GetTasksByProjectIdAsync(int projectId)
        {
            _logger.LogInformation("Fetching tasks for project: {ProjectId}", projectId);
            return await _taskRepository.GetTasksByProjectIdAsync(projectId);
        }

        public async Task<IEnumerable<ProjectTask>> GetTasksByAssigneeIdAsync(int assigneeId)
        {
            _logger.LogInformation("Fetching tasks for assignee: {AssigneeId}", assigneeId);
            return await _taskRepository.GetTasksByAssigneeIdAsync(assigneeId);
        }

        public async Task<IEnumerable<ProjectTask>> GetTasksByStatusAsync(CurrentTaskStatus status)
        {
            _logger.LogInformation("Fetching tasks with status: {Status}", status);
            return await _taskRepository.GetTasksByStatusAsync(status);
        }

        public async Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync()
        {
            _logger.LogInformation("Fetching overdue tasks");
            return await _taskRepository.GetOverdueTasksAsync();
        }

        public async Task UpdateTaskAsync(int taskId, string title, string description, Priority priority, DateTime? dueDate)
        {
            _logger.LogInformation("Updating task: {TaskId}", taskId);

            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                throw new NotFoundException(ErrorMessages.TaskNotFound);
            }

            task.UpdateDetails(title, description);
            task.UpdatePriority(priority);
            task.UpdateDueDate(dueDate);

            await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task updated successfully: {TaskId}", taskId);
        }

        public async Task AssignTaskAsync(int taskId, int userId)
        {
            _logger.LogInformation("Assigning task {TaskId} to user {UserId}", taskId, userId);

            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                throw new NotFoundException(ErrorMessages.TaskNotFound);
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", userId);
                throw new NotFoundException(ErrorMessages.UserNotFound);
            }

            task.Assign(userId);
            await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task assigned successfully: {TaskId}", taskId);
        }

        public async Task UnassignTaskAsync(int taskId)
        {
            _logger.LogInformation("Unassigning task: {TaskId}", taskId);

            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                throw new NotFoundException(ErrorMessages.TaskNotFound);
            }

            task.Unassign();
            await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task unassigned successfully: {TaskId}", taskId);
        }

        public async Task StartTaskAsync(int taskId)
        {
            _logger.LogInformation("Starting task: {TaskId}", taskId);

            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                throw new NotFoundException(ErrorMessages.TaskNotFound);
            }

            task.MoveToInProgress();
            await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task started successfully: {TaskId}", taskId);
        }

        public async Task MoveTaskToReviewAsync(int taskId)
        {
            _logger.LogInformation("Moving task to review: {TaskId}", taskId);

            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                throw new NotFoundException(ErrorMessages.TaskNotFound);
            }

            task.MoveToReview();
            await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task moved to review successfully: {TaskId}", taskId);
        }

        public async Task CompleteTaskAsync(int taskId)
        {
            _logger.LogInformation("Completing task: {TaskId}", taskId);

            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                throw new NotFoundException(ErrorMessages.TaskNotFound);
            }

            task.Complete();
            await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task completed successfully: {TaskId}", taskId);
        }

        public async Task CancelTaskAsync(int taskId)
        {
            _logger.LogInformation("Cancelling task: {TaskId}", taskId);

            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                throw new NotFoundException(ErrorMessages.TaskNotFound);
            }

            task.Cancel();
            await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task cancelled successfully: {TaskId}", taskId);
        }

        public async Task ReopenTaskAsync(int taskId)
        {
            _logger.LogInformation("Reopening task: {TaskId}", taskId);

            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                throw new NotFoundException(ErrorMessages.TaskNotFound);
            }

            task.Reopen();
            await _taskRepository.UpdateAsync(task);
            _logger.LogInformation("Task reopened successfully: {TaskId}", taskId);
        }

        public async Task DeleteTaskAsync(int taskId)
        {
            _logger.LogInformation("Deleting task: {TaskId}", taskId);

            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                throw new NotFoundException(ErrorMessages.TaskNotFound);
            }

            await _taskRepository.DeleteAsync(task);
            _logger.LogInformation("Task deleted successfully: {TaskId}", taskId);
        }
    }
}