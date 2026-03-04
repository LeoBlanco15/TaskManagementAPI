using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Entities
{
    public class ProjectTask : BaseEntity
    {
        public string Title { get; private set; }
        public string Description { get; private set; }
        public CurrentTaskStatus Status { get; private set; }
        public Priority Priority { get; private set; }

        public int ProjectId { get; private set; }
        public int CreatedById { get; private set; }
        public int? AssignedToId { get; private set; }

        public DateTime? DueDate { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        // Navigation properties
        public Project Project { get; private set; }
        public User CreatedBy { get; private set; }
        public User? AssignedTo { get; private set; }

        // Private constructor for EF Core
        private ProjectTask()
        {
            Title = string.Empty;
            Description = string.Empty;
            Project = null!;
            CreatedBy = null!;
        }

        // Factory method
        public static ProjectTask Create(string title, string description, int projectId, int createdById, Priority priority, DateTime? dueDate = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Task title cannot be empty", nameof(title));

            return new ProjectTask
            {
                Title = title,
                Description = description ?? string.Empty,
                ProjectId = projectId,
                CreatedById = createdById,
                Priority = priority,
                Status = CurrentTaskStatus.Todo,
                DueDate = dueDate
            };
        }

        // Behavior methods
        public void UpdateDetails(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Task title cannot be empty", nameof(title));

            Title = title;
            Description = description ?? string.Empty;
            MarkAsUpdated();
        }

        public void UpdatePriority(Priority priority)
        {
            Priority = priority;
            MarkAsUpdated();
        }

        public void UpdateDueDate(DateTime? dueDate)
        {
            DueDate = dueDate;
            MarkAsUpdated();
        }

        public void Assign(int userId)
        {
            AssignedToId = userId;
            MarkAsUpdated();
        }

        public void Unassign()
        {
            AssignedToId = null;
            MarkAsUpdated();
        }

        public void MoveToInProgress()
        {
            if (Status == CurrentTaskStatus.Done)
                throw new InvalidOperationException("Cannot move completed task back to in progress");

            Status = CurrentTaskStatus.InProgress;
            MarkAsUpdated();
        }

        public void MoveToReview()
        {
            if (Status != CurrentTaskStatus.InProgress)
                throw new InvalidOperationException("Task must be in progress before moving to review");

            Status = CurrentTaskStatus.InReview;
            MarkAsUpdated();
        }

        public void Complete()
        {
            Status = CurrentTaskStatus.Done;
            CompletedAt = DateTime.UtcNow;
            MarkAsUpdated();
        }

        public void Cancel()
        {
            Status = CurrentTaskStatus.Cancelled;
            MarkAsUpdated();
        }

        public void Reopen()
        {
            if (Status == CurrentTaskStatus.Done || Status == CurrentTaskStatus.Cancelled)
            {
                Status = CurrentTaskStatus.Todo;
                CompletedAt = null;
                MarkAsUpdated();
            }
        }

        public bool IsOverdue() => DueDate.HasValue && DueDate.Value < DateTime.UtcNow && Status != CurrentTaskStatus.Done && Status != CurrentTaskStatus.Cancelled;
    }
}
