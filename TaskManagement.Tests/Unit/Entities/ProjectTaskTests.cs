using FluentAssertions;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;

namespace TaskManagement.Tests.Unit.Entities
{
    public class ProjectTaskTests
    {
        [Fact]
        public void Create_WithValidData_ShouldCreateTask()
        {
            // Arrange
            var title = "Test Task";
            var description = "Test Description";
            var projectId = 1;
            var createdById = 1;
            var priority = Priority.High;
            var dueDate = DateTime.UtcNow.AddDays(7);

            // Act
            var task = ProjectTask.Create(title, description, projectId, createdById, priority, dueDate);

            // Assert
            task.Should().NotBeNull();
            task.Title.Should().Be(title);
            task.Description.Should().Be(description);
            task.ProjectId.Should().Be(projectId);
            task.CreatedById.Should().Be(createdById);
            task.Priority.Should().Be(priority);
            task.Status.Should().Be(CurrentTaskStatus.Todo);
            task.DueDate.Should().Be(dueDate);
        }

        [Fact]
        public void Create_WithEmptyTitle_ShouldThrowArgumentException()
        {
            // Act
            Action act = () => ProjectTask.Create("", "Desc", 1, 1, Priority.Medium, null);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithMessage("*Task title cannot be empty*");
        }

        [Fact]
        public void Assign_ShouldSetAssignedToId()
        {
            // Arrange
            var task = ProjectTask.Create("Task", "Desc", 1, 1, Priority.Medium, null);
            var userId = 5;

            // Act
            task.Assign(userId);

            // Assert
            task.AssignedToId.Should().Be(userId);
        }

        [Fact]
        public void Unassign_ShouldClearAssignedToId()
        {
            // Arrange
            var task = ProjectTask.Create("Task", "Desc", 1, 1, Priority.Medium, null);
            task.Assign(5);

            // Act
            task.Unassign();

            // Assert
            task.AssignedToId.Should().BeNull();
        }

        [Fact]
        public void MoveToInProgress_ShouldUpdateStatus()
        {
            // Arrange
            var task = ProjectTask.Create("Task", "Desc", 1, 1, Priority.Medium, null);

            // Act
            task.MoveToInProgress();

            // Assert
            task.Status.Should().Be(CurrentTaskStatus.InProgress);
        }

        [Fact]
        public void Complete_ShouldUpdateStatusAndSetCompletedAt()
        {
            // Arrange
            var task = ProjectTask.Create("Task", "Desc", 1, 1, Priority.Medium, null);

            // Act
            task.Complete();

            // Assert
            task.Status.Should().Be(CurrentTaskStatus.Done);
            task.CompletedAt.Should().NotBeNull();
            task.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void MoveToReview_FromTodo_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var task = ProjectTask.Create("Task", "Desc", 1, 1, Priority.Medium, null);

            // Act
            Action act = () => task.MoveToReview();

            // Assert
            act.Should().Throw<InvalidOperationException>()
                .WithMessage("*Task must be in progress*");
        }

        [Fact]
        public void MoveToReview_FromInProgress_ShouldUpdateStatus()
        {
            // Arrange
            var task = ProjectTask.Create("Task", "Desc", 1, 1, Priority.Medium, null);
            task.MoveToInProgress();

            // Act
            task.MoveToReview();

            // Assert
            task.Status.Should().Be(CurrentTaskStatus.InReview);
        }

        [Fact]
        public void IsOverdue_WithPastDueDateAndNotDone_ShouldReturnTrue()
        {
            // Arrange
            var task = ProjectTask.Create("Task", "Desc", 1, 1, Priority.Medium, DateTime.UtcNow.AddDays(-1));

            // Act
            var isOverdue = task.IsOverdue();

            // Assert
            isOverdue.Should().BeTrue();
        }

        [Fact]
        public void IsOverdue_WithCompletedTask_ShouldReturnFalse()
        {
            // Arrange
            var task = ProjectTask.Create("Task", "Desc", 1, 1, Priority.Medium, DateTime.UtcNow.AddDays(-1));
            task.Complete();

            // Act
            var isOverdue = task.IsOverdue();

            // Assert
            isOverdue.Should().BeFalse();
        }
    }
}