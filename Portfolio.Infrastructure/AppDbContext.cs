using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfolio.Infrastructure
{
	public class AppDbContext :DbContext
	{
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }


		public DbSet<Profile> Profiles => Set<Profile>();
		public DbSet<Skill> Skills => Set<Skill>();
		public DbSet<Project> Projects => Set<Project>();
		public DbSet<ProjectSkill> ProjectSkills => Set<ProjectSkill>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			
			modelBuilder.Entity<Profile>().HasData(
				new Profile
				{
					Id = 1,
					FullName = "Eslam Elsayed",
					Intro = "Short intro...",
					Bio = "Longer bio...",
					ProfileImageUrl = null
				}
			);
		}
	}
}
