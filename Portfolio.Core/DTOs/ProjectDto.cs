// DTOs/ProjectDtos.cs
namespace Portfolio.Core.DTOs
{
	public class ProjectDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string? Description { get; set; }
		public string? ImageUrl { get; set; }
		public string? GithubLink { get; set; }
		public string? DemoLink { get; set; }
		public List<ProjectSkillDto> ProjectSkills { get; set; } = new();
	}

	public class CreateProjectDto
	{
		public string Name { get; set; } = string.Empty;
		public string? Description { get; set; }
		public string? ImageUrl { get; set; }
		public string? GithubLink { get; set; }
		public string? DemoLink { get; set; }
		public List<CreateProjectSkillDto> ProjectSkills { get; set; } = new();
	}

	public class UpdateProjectDto : CreateProjectDto
	{
		public int Id { get; set; }
	}

	public class ProjectSkillDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string? LogoUrl { get; set; }
		public string? Description { get; set; }
	}

	public class CreateProjectSkillDto
	{
		public string Name { get; set; } = string.Empty;
		public string? LogoUrl { get; set; }
		public string? Description { get; set; }
	}
}
