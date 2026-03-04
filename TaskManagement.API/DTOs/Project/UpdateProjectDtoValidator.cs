using FluentValidation;

namespace TaskManagement.API.DTOs.Project
{
    public class UpdateProjectDtoValidator : AbstractValidator<UpdateProjectDto>
    {
        public UpdateProjectDtoValidator()
        {
            RuleFor(project => project.Name)
                .NotEmpty().WithMessage("Project name is required")
                .MaximumLength(200).WithMessage("Project name cannot exceed 200 characters");

            RuleFor(project => project.Description)
                .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters");

            RuleFor(project => project.EndDate)
                .GreaterThanOrEqualTo(project => project.StartDate)
                .When(project => project.StartDate.HasValue && project.EndDate.HasValue)
                .WithMessage("End date must be after or equal to start date");
        }
    }
}