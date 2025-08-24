using System;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Portfolio.Core.Models
{
	public class Profile
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.None)] // عشان نتحكم في Id
		public int Id { get; set; } = 1;

		[Required, MaxLength(200)]
		public string FullName { get; set; } = string.Empty;

		[MaxLength(800)]
		public string? Intro { get; set; }

		[MaxLength(2000)]
		public string? Bio { get; set; }

		[MaxLength(500)]
		public string? ProfileImageUrl { get; set; }

	}
}
