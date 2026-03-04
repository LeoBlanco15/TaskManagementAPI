using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Models;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories
{
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {
        public ProjectRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _dbSet
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetProjectsByOwnerIdAsync(int ownerId)
        {
            return await _dbSet
                .Where(p => p.OwnerId == ownerId)
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetArchivedProjectsAsync()
        {
            return await _dbSet
                .Where(p => p.IsArchived)
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
        {
            return await _dbSet
                .Where(p => !p.IsArchived)
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .ToListAsync();
        }

        public override async Task<Project?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PagedResult<Project>> GetProjectsPagedAsync(ProjectFilterParams filterParams)
        {
            var query = _dbSet
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .AsQueryable();

            // Apply filters
            if (filterParams.OwnerId.HasValue)
            {
                query = query.Where(p => p.OwnerId == filterParams.OwnerId.Value);
            }

            if (filterParams.IsArchived.HasValue)
            {
                query = query.Where(p => p.IsArchived == filterParams.IsArchived.Value);
            }

            if (!string.IsNullOrWhiteSpace(filterParams.SearchTerm))
            {
                var searchTerm = filterParams.SearchTerm.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Description.ToLower().Contains(searchTerm));
            }

            // Apply sorting
            query = filterParams.SortBy?.ToLower() switch
            {
                "name" => filterParams.SortDescending
                    ? query.OrderByDescending(p => p.Name)
                    : query.OrderBy(p => p.Name),
                "startdate" => filterParams.SortDescending
                    ? query.OrderByDescending(p => p.StartDate)
                    : query.OrderBy(p => p.StartDate),
                "enddate" => filterParams.SortDescending
                    ? query.OrderByDescending(p => p.EndDate)
                    : query.OrderBy(p => p.EndDate),
                _ => filterParams.SortDescending
                    ? query.OrderByDescending(p => p.CreatedAt)
                    : query.OrderBy(p => p.CreatedAt)
            };

            // Get total count
            var totalCount = await query.CountAsync();

            // Apply pagination
            var items = await query
                .Skip((filterParams.PageNumber - 1) * filterParams.PageSize)
                .Take(filterParams.PageSize)
                .ToListAsync();

            return new PagedResult<Project>(items, totalCount, filterParams.PageNumber, filterParams.PageSize);
        }
    }
}