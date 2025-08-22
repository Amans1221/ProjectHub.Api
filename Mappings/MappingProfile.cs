using AutoMapper;
using ProjectHub.Api.DTOs;
using ProjectHub.Api.Models;

namespace ProjectHub.Api.Mappings;
public class MappingProfile : Profile {
  public MappingProfile() {
    CreateMap<Project, ProjectDto>()
      .ForMember(d => d.OwnerEmail, o => o.MapFrom(s => s.Owner!.Email));
    CreateMap<ProjectCreateDto, Project>();
    CreateMap<TaskItem, TaskDto>()
      .ForMember(d => d.AssigneeEmail, o => o.MapFrom(s => s.Assignee != null ? s.Assignee.Email : null))
      .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
    CreateMap<TaskCreateDto, TaskItem>();
  }
}
