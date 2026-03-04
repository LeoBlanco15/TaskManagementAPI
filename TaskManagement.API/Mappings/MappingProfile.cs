using AutoMapper;
using TaskManagement.API.DTOs.Common;
using TaskManagement.API.DTOs.Project;
using TaskManagement.API.DTOs.Task;
using TaskManagement.API.DTOs.User;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Models;

namespace TaskManagement.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserResponseDto>();

            // Project mappings
            CreateMap<Project, ProjectResponseDto>()
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Owner.GetFullName()))
                .ForMember(dest => dest.TaskCount, opt => opt.MapFrom(src => src.Tasks.Count));

            // Task mappings
            CreateMap<ProjectTask, TaskResponseDto>()
                .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project.Name))
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.GetFullName()))
                .ForMember(dest => dest.AssignedToName, opt => opt.MapFrom(src => src.AssignedTo != null ? src.AssignedTo.GetFullName() : null))
                .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src => src.IsOverdue()));

            // Paged result mappings
            CreateMap(typeof(PagedResult<>), typeof(PagedResponseDto<>));
        }
    }
}