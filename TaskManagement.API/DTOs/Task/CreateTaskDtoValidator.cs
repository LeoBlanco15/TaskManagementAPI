using FluentValidation;

namespace TaskManagement.API.DTOs.Task
{
    public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
    {
        public CreateTaskDtoValidator()
        {
            RuleFor(task => task.Title)
                .NotEmpty().WithMessage("Task title is required")
                .MaximumLength(300).WithMessage("Title cannot exceed 300 characters");

            RuleFor(task => task.Description)
                .MaximumLength(3000).WithMessage("Description cannot exceed 3000 characters");

            RuleFor(task => task.ProjectId)
                .GreaterThan(0).WithMessage("Project ID must be greater than 0");

            RuleFor(task => task.CreatedById)
                .GreaterThan(0).WithMessage("Creator ID must be greater than 0");

            RuleFor(task => task.Priority)
                .IsInEnum().WithMessage("Invalid priority");

            RuleFor(task => task.AssignedToId)
                .GreaterThan(0).WithMessage("Assignee ID must be greater than 0")
                .When(x => x.AssignedToId.HasValue);

            RuleFor(task => task.DueDate)
                .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
                .WithMessage("Due date cannot be in the past")
                .When(task => task.DueDate.HasValue);
        }
    }
}