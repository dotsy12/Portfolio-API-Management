using AutoMapper;
using Portfolio.Core.Models;
using Portfolio.Core.DTOs;

namespace Portfolio.Core.Mapping
{
	public class MappingProfile : AutoMapper.Profile
	{
		public MappingProfile()
		{
			// Project <-> ProjectDto (مع ProjectSkills)
			CreateMap<Project, ProjectDto>()
				.ForMember(dest => dest.ProjectSkills, opt => opt.MapFrom(src => src.ProjectSkills));

			CreateMap<ProjectSkill, ProjectSkillDto>().ReverseMap();

			CreateMap<CreateProjectDto, Project>()
				.ForMember(dest => dest.ProjectSkills, opt => opt.MapFrom(src => src.ProjectSkills));

			CreateMap<CreateProjectSkillDto, ProjectSkill>();

			CreateMap<UpdateProjectDto, Project>()
				.ForMember(dest => dest.ProjectSkills, opt => opt.MapFrom(src => src.ProjectSkills));

			// Skill Mappings
			CreateMap<Skill, SkillDto>().ReverseMap();
			CreateMap<CreateSkillDto, Skill>();
			CreateMap<UpdateSkillDto, Skill>();
		}
	}
}
