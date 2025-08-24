using System;

using System.ComponentModel.DataAnnotations;


namespace Portfolio.Core.Models
{
	// Skill.cs
	public class Skill
	{
		[Key]
		public int Id { get; set; }

		[Required, MaxLength(120)]
		public string Name { get; set; } = string.Empty;

		[MaxLength(500)]
		public string? LogoUrl { get; set; }

		[MaxLength(1000)]
		public string? Description { get; set; }
	}

}
