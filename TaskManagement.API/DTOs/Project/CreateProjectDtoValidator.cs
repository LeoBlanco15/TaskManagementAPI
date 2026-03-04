using FluentValidation;

namespace TaskManagement.API.DTOs.Project
{
    public class CreateProjectDtoValidator : AbstractValidator<CreateProjectDto>
    {
        public CreateProjectDtoValidator()
        {
            RuleFor(project => project.Name)
                .NotEmpty().WithMessage("Project name is required")
                .MaximumLength(200).WithMessage("Project name cannot exceed 200 characters");

            RuleFor(project => project.Description)
                .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters");

            RuleFor(project => project.OwnerId)
                .GreaterThan(0).WithMessage("Owner ID must be greater than 0");

            RuleFor(project => project.EndDate)
                .GreaterThanOrEqualTo(project => project.StartDate)
                .When(project => project.StartDate.HasValue && project.EndDate.HasValue)
                .WithMessage("End date must be after or equal to start date");
        }
    }
}