using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Models;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories
{
    public class ProjectTaskRepository : Repository<ProjectTask>, IProjectTaskRepository
    {
        public ProjectTaskRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<ProjectTask>> GetAllAsync()
        {
            return await _dbSet
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetTasksByProjectIdAsync(int projectId)
        {
            return await _dbSet
                .Where(t => t.ProjectId == projectId)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetTasksByAssigneeIdAsync(int assigneeId)
        {
            return await _dbSet
                .Where(t => t.AssignedToId == assigneeId)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetTasksByStatusAsync(CurrentTaskStatus status)
        {
            return await _dbSet
                .Where(t => t.Status == status)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync()
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .Where(t => t.DueDate.HasValue
                    && t.DueDate.Value < now
                    && t.Status != CurrentTaskStatus.Done
                    && t.Status != CurrentTaskStatus.Cancelled)
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .ToListAsync();
        }

        public override async Task<ProjectTask?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<PagedResult<ProjectTask>> GetTasksPagedAsync(TaskFilterParams filterParams)
        {
            var query = _dbSet
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .AsQueryable();

            // Apply filters
            if (filterParams.ProjectId.HasValue)
            {
                query = query.Where(t => t.ProjectId == filterParams.ProjectId.Value);
            }

            if (filterParams.AssignedToId.HasValue)
            {
                query = query.Where(t => t.AssignedToId == filterParams.AssignedToId.Value);
            }

            if (filterParams.CreatedById.HasValue)
            {
                query = query.Where(t => t.CreatedById == filterParams.CreatedById.Value);
            }

            if (filterParams.Status.HasValue)
            {
                query = query.Where(t => t.Status == filterParams.Status.Value);
            }

            if (filterParams.Priority.HasValue)
            {
                query = query.Where(t => t.Priority == filterParams.Priority.Value);
            }

            if (filterParams.IsOverdue.HasValue && filterParams.IsOverdue.Value)
            {
                var now = DateTime.UtcNow;
                query = query.Where(t => t.DueDate.HasValue
                    && t.DueDate.Value < now
                    && t.Status != CurrentTaskStatus.Done
                    && t.Status != CurrentTaskStatus.Cancelled);
            }

            if (!string.IsNullOrWhiteSpace(filterParams.SearchTerm))
            {
                var searchTerm = filterParams.SearchTerm.ToLower();
                query = query.Where(t =>
                    t.Title.ToLower().Contains(searchTerm) ||
                    t.Description.ToLower().Contains(searchTerm));
            }

            // Apply sorting
            query = filterParams.SortBy?.ToLower() switch
            {
                "title" => filterParams.SortDescending
                    ? query.OrderByDescending(t => t.Title)
                    : query.OrderBy(t => t.Title),
                "status" => filterParams.SortDescending
                    ? query.OrderByDescending(t => t.Status)
                    : query.OrderBy(t => t.Status),
                "priority" => filterParams.SortDescending
                    ? query.OrderByDescending(t => t.Priority)
                    : query.OrderBy(t => t.Priority),
                "duedate" => filterParams.SortDescending
                    ? query.OrderByDescending(t => t.DueDate)
                    : query.OrderBy(t => t.DueDate),
                _ => filterParams.SortDescending
                    ? query.OrderByDescending(t => t.CreatedAt)
                    : query.OrderBy(t => t.CreatedAt)
            };

            // Get total count
            var totalCount = await query.CountAsync();

            // Apply pagination
            var items = await query
                .Skip((filterParams.PageNumber - 1) * filterParams.PageSize)
                .Take(filterParams.PageSize)
                .ToListAsync();

            return new PagedResult<ProjectTask>(items, totalCount, filterParams.PageNumber, filterParams.PageSize);
        }
    }
}