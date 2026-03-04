using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.API.DTOs.Common;
using TaskManagement.API.DTOs.Task;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Models;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly IProjectTaskService _taskService;
        private readonly IMapper _mapper;
        private readonly ILogger<TasksController> _logger;

        public TasksController(
            IProjectTaskService taskService,
            IMapper mapper,
            ILogger<TasksController> logger)
        {
            _taskService = taskService;
            _mapper = mapper;
            _logger = logger;
        }

        // GET: api/tasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetAllTasks()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            var taskDtos = _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
            return Ok(taskDtos);
        }

        // GET: api/tasks/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResponseDto<TaskResponseDto>>> GetTasksPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? projectId = null,
            [FromQuery] int? assignedToId = null,
            [FromQuery] int? createdById = null,
            [FromQuery] CurrentTaskStatus? status = null,
            [FromQuery] Priority? priority = null,
            [FromQuery] bool? isOverdue = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? sortBy = "CreatedAt",
            [FromQuery] bool sortDescending = true)
        {
            var filterParams = new TaskFilterParams
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                ProjectId = projectId,
                AssignedToId = assignedToId,
                CreatedById = createdById,
                Status = status,
                Priority = priority,
                IsOverdue = isOverdue,
                SearchTerm = searchTerm,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var pagedResult = await _taskService.GetTasksPagedAsync(filterParams);

            var response = new PagedResponseDto<TaskResponseDto>
            {
                Items = _mapper.Map<IEnumerable<TaskResponseDto>>(pagedResult.Items),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalCount = pagedResult.TotalCount,
                TotalPages = pagedResult.TotalPages,
                HasPreviousPage = pagedResult.HasPreviousPage,
                HasNextPage = pagedResult.HasNextPage
            };

            return Ok(response);
        }

        // GET: api/tasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskResponseDto>> GetTask(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);

            if (task == null)
                return NotFound(new { message = "Task not found" });

            var taskDto = _mapper.Map<TaskResponseDto>(task);
            return Ok(taskDto);
        }

        // GET: api/tasks/project/5
        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasksByProject(int projectId)
        {
            var tasks = await _taskService.GetTasksByProjectIdAsync(projectId);
            var taskDtos = _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
            return Ok(taskDtos);
        }

        // GET: api/tasks/assignee/5
        [HttpGet("assignee/{assigneeId}")]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasksByAssignee(int assigneeId)
        {
            var tasks = await _taskService.GetTasksByAssigneeIdAsync(assigneeId);
            var taskDtos = _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
            return Ok(taskDtos);
        }

        // GET: api/tasks/status/InProgress
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasksByStatus(CurrentTaskStatus status)
        {
            var tasks = await _taskService.GetTasksByStatusAsync(status);
            var taskDtos = _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
            return Ok(taskDtos);
        }

        // GET: api/tasks/overdue
        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetOverdueTasks()
        {
            var tasks = await _taskService.GetOverdueTasksAsync();
            var taskDtos = _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
            return Ok(taskDtos);
        }

        // POST: api/tasks
        [HttpPost]
        public async Task<ActionResult<TaskResponseDto>> CreateTask(CreateTaskDto createTaskDto)
        {
            var task = await _taskService.CreateTaskAsync(
                createTaskDto.Title,
                createTaskDto.Description,
                createTaskDto.ProjectId,
                createTaskDto.CreatedById,
                createTaskDto.Priority,
                createTaskDto.AssignedToId,
                createTaskDto.DueDate
            );

            var taskDto = _mapper.Map<TaskResponseDto>(task);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, taskDto);
        }

        // PUT: api/tasks/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto updateTaskDto)
        {
            await _taskService.UpdateTaskAsync(
                id,
                updateTaskDto.Title,
                updateTaskDto.Description,
                updateTaskDto.Priority,
                updateTaskDto.DueDate
            );

            return NoContent();
        }

        // PUT: api/tasks/5/assign/3
        [HttpPut("{id}/assign/{userId}")]
        public async Task<IActionResult> AssignTask(int id, int userId)
        {
            await _taskService.AssignTaskAsync(id, userId);
            return NoContent();
        }

        // PUT: api/tasks/5/unassign
        [HttpPut("{id}/unassign")]
        public async Task<IActionResult> UnassignTask(int id)
        {
            await _taskService.UnassignTaskAsync(id);
            return NoContent();
        }

        // PUT: api/tasks/5/start
        [HttpPut("{id}/start")]
        public async Task<IActionResult> StartTask(int id)
        {
            await _taskService.StartTaskAsync(id);
            return NoContent();
        }

        // PUT: api/tasks/5/review
        [HttpPut("{id}/review")]
        public async Task<IActionResult> MoveTaskToReview(int id)
        {
            await _taskService.MoveTaskToReviewAsync(id);
            return NoContent();
        }

        // PUT: api/tasks/5/complete
        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteTask(int id)
        {
            await _taskService.CompleteTaskAsync(id);
            return NoContent();
        }

        // PUT: api/tasks/5/cancel
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelTask(int id)
        {
            await _taskService.CancelTaskAsync(id);
            return NoContent();
        }

        // PUT: api/tasks/5/reopen
        [HttpPut("{id}/reopen")]
        public async Task<IActionResult> ReopenTask(int id)
        {
            await _taskService.ReopenTaskAsync(id);
            return NoContent();
        }

        // DELETE: api/tasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            await _taskService.DeleteTaskAsync(id);
            return NoContent();
        }
    }
}