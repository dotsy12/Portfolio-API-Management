// DTOs/SkillDtos.cs
namespace Portfolio.Core.DTOs
{
	public class SkillDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string? LogoUrl { get; set; }
		public string? Description { get; set; }
	}

	public class CreateSkillDto
	{
		public string Name { get; set; } = string.Empty;
		public string? LogoUrl { get; set; }
		public string? Description { get; set; }
	}

	public class UpdateSkillDto : CreateSkillDto
	{
		public int Id { get; set; }
	}
}
