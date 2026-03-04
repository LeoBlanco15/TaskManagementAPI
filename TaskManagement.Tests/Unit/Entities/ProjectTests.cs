using FluentAssertions;
using TaskManagement.Core.Entities;

namespace TaskManagement.Tests.Unit.Entities
{
    public class ProjectTests
    {
        [Fact]
        public void Create_WithValidData_ShouldCreateProject()
        {
            // Arrange
            var name = "Test Project";
            var description = "Test Description";
            var ownerId = 1;
            var startDate = DateTime.UtcNow;
            var endDate = DateTime.UtcNow.AddDays(30);

            // Act
            var project = Project.Create(name, description, ownerId, startDate, endDate);

            // Assert
            project.Should().NotBeNull();
            project.Name.Should().Be(name);
            project.Description.Should().Be(description);
            project.OwnerId.Should().Be(ownerId);
            project.StartDate.Should().Be(startDate);
            project.EndDate.Should().Be(endDate);
            project.IsArchived.Should().BeFalse();
        }

        [Fact]
        public void Create_WithEmptyName_ShouldThrowArgumentException()
        {
            // Act
            Action act = () => Project.Create("", "Description", 1, null, null);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithMessage("*Project name cannot be empty*");
        }

        [Fact]
        public void Create_WithEndDateBeforeStartDate_ShouldThrowArgumentException()
        {
            // Arrange
            var startDate = DateTime.UtcNow;
            var endDate = DateTime.UtcNow.AddDays(-10);

            // Act
            Action act = () => Project.Create("Project", "Desc", 1, startDate, endDate);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithMessage("*End date cannot be before start date*");
        }

        [Fact]
        public void Archive_ShouldSetIsArchivedToTrue()
        {
            // Arrange
            var project = Project.Create("Project", "Desc", 1, null, null);

            // Act
            project.Archive();

            // Assert
            project.IsArchived.Should().BeTrue();
        }

        [Fact]
        public void Unarchive_ShouldSetIsArchivedToFalse()
        {
            // Arrange
            var project = Project.Create("Project", "Desc", 1, null, null);
            project.Archive();

            // Act
            project.Unarchive();

            // Assert
            project.IsArchived.Should().BeFalse();
        }

        [Fact]
        public void IsOverdue_WithExpiredProject_ShouldReturnTrue()
        {
            // Arrange
            var project = Project.Create("Project", "Desc", 1, null, DateTime.UtcNow.AddDays(-1));

            // Act
            var isOverdue = project.IsOverdue();

            // Assert
            isOverdue.Should().BeTrue();
        }

        [Fact]
        public void IsOverdue_WithFutureEndDate_ShouldReturnFalse()
        {
            // Arrange
            var project = Project.Create("Project", "Desc", 1, null, DateTime.UtcNow.AddDays(10));

            // Act
            var isOverdue = project.IsOverdue();

            // Assert
            isOverdue.Should().BeFalse();
        }
    }
}