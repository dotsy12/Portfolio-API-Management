using System;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Core.Models
{
	public class Project
	{
		[Key]
		public int Id { get; set; }

		[Required, MaxLength(200)]
		public string Name { get; set; } = string.Empty;

		[MaxLength(2000)]
		public string? Description { get; set; }

		[MaxLength(500)]
		public string? ImageUrl { get; set; }

		[MaxLength(500)]
		public string? GithubLink { get; set; }

		[MaxLength(500)]
		public string? DemoLink { get; set; }

		// Navigation
		public ICollection<ProjectSkill> ProjectSkills { get; set; } = new List<ProjectSkill>();
	}
}
