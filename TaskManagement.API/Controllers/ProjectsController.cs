using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.API.DTOs.Common;
using TaskManagement.API.DTOs.Project;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Models;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IMapper _mapper;
        private readonly ILogger<ProjectsController> _logger;

        public ProjectsController(
            IProjectService projectService,
            IMapper mapper,
            ILogger<ProjectsController> logger)
        {
            _projectService = projectService;
            _mapper = mapper;
            _logger = logger;
        }

        // GET: api/projects
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectResponseDto>>> GetAllProjects()
        {
            var projects = await _projectService.GetAllProjectsAsync();
            var projectDtos = _mapper.Map<IEnumerable<ProjectResponseDto>>(projects);
            return Ok(projectDtos);
        }

        // GET: api/projects/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResponseDto<ProjectResponseDto>>> GetProjectsPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? ownerId = null,
            [FromQuery] bool? isArchived = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? sortBy = "CreatedAt",
            [FromQuery] bool sortDescending = true)
        {
            var filterParams = new ProjectFilterParams
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                OwnerId = ownerId,
                IsArchived = isArchived,
                SearchTerm = searchTerm,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var pagedResult = await _projectService.GetProjectsPagedAsync(filterParams);

            var response = new PagedResponseDto<ProjectResponseDto>
            {
                Items = _mapper.Map<IEnumerable<ProjectResponseDto>>(pagedResult.Items),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalCount = pagedResult.TotalCount,
                TotalPages = pagedResult.TotalPages,
                HasPreviousPage = pagedResult.HasPreviousPage,
                HasNextPage = pagedResult.HasNextPage
            };

            return Ok(response);
        }

        // GET: api/projects/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectResponseDto>> GetProject(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);

            if (project == null)
                return NotFound(new { message = "Project not found" });

            var projectDto = _mapper.Map<ProjectResponseDto>(project);
            return Ok(projectDto);
        }

        // GET: api/projects/owner/5
        [HttpGet("owner/{ownerId}")]
        public async Task<ActionResult<IEnumerable<ProjectResponseDto>>> GetProjectsByOwner(int ownerId)
        {
            var projects = await _projectService.GetProjectsByOwnerIdAsync(ownerId);
            var projectDtos = _mapper.Map<IEnumerable<ProjectResponseDto>>(projects);
            return Ok(projectDtos);
        }

        // GET: api/projects/archived
        [HttpGet("archived")]
        public async Task<ActionResult<IEnumerable<ProjectResponseDto>>> GetArchivedProjects()
        {
            var projects = await _projectService.GetArchivedProjectsAsync();
            var projectDtos = _mapper.Map<IEnumerable<ProjectResponseDto>>(projects);
            return Ok(projectDtos);
        }

        // GET: api/projects/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<ProjectResponseDto>>> GetActiveProjects()
        {
            var projects = await _projectService.GetActiveProjectsAsync();
            var projectDtos = _mapper.Map<IEnumerable<ProjectResponseDto>>(projects);
            return Ok(projectDtos);
        }

        // POST: api/projects
        [HttpPost]
        public async Task<ActionResult<ProjectResponseDto>> CreateProject(CreateProjectDto createProjectDto)
        {
            var project = await _projectService.CreateProjectAsync(
                createProjectDto.Name,
                createProjectDto.Description,
                createProjectDto.OwnerId,
                createProjectDto.StartDate,
                createProjectDto.EndDate
            );

            var projectDto = _mapper.Map<ProjectResponseDto>(project);
            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, projectDto);
        }

        // PUT: api/projects/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(int id, UpdateProjectDto updateProjectDto)
        {
            await _projectService.UpdateProjectAsync(
                id,
                updateProjectDto.Name,
                updateProjectDto.Description,
                updateProjectDto.StartDate,
                updateProjectDto.EndDate
            );

            return NoContent();
        }

        // PUT: api/projects/5/archive
        [HttpPut("{id}/archive")]
        public async Task<IActionResult> ArchiveProject(int id)
        {
            await _projectService.ArchiveProjectAsync(id);
            return NoContent();
        }

        // PUT: api/projects/5/unarchive
        [HttpPut("{id}/unarchive")]
        public async Task<IActionResult> UnarchiveProject(int id)
        {
            await _projectService.UnarchiveProjectAsync(id);
            return NoContent();
        }

        // DELETE: api/projects/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            await _projectService.DeleteProjectAsync(id);
            return NoContent();
        }
    }
}