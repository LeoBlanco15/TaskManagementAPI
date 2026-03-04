using FluentValidation;

namespace TaskManagement.API.DTOs.Task
{
    public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
    {
        public UpdateTaskDtoValidator()
        {
            RuleFor(task => task.Title)
                .NotEmpty().WithMessage("Task title is required")
                .MaximumLength(300).WithMessage("Title cannot exceed 300 characters");

            RuleFor(task => task.Description)
                .MaximumLength(3000).WithMessage("Description cannot exceed 3000 characters");

            RuleFor(task => task.Priority)
                .IsInEnum().WithMessage("Invalid priority");
        }
    }
}