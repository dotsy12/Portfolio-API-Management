using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Portfolio.Core.Models
{
	// ProjectSkill.cs
	public class ProjectSkill
	{
		[Key]
		public int Id { get; set; }

		[Required, MaxLength(150)]
		public string Name { get; set; } = string.Empty;

		[MaxLength(500)]
		public string? LogoUrl { get; set; }

		[MaxLength(1000)]
		public string? Description { get; set; }

		// FK
		[ForeignKey("Project")]
		public int ProjectId { get; set; }
		public Project? Project { get; set; }
	}

}
