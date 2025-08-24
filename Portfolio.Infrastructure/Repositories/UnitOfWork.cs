using Portfolio.Core.Interfaces;
using Portfolio.Core.Models;

using Portfolio.Infrastructure.Repositories;

namespace Portfolio.Infrastructure
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly AppDbContext _context;

		public IGenericRepository<Project> Projects { get; }
		public IGenericRepository<Skill> Skills { get; }
		public IGenericRepository<Profile> Profile { get; }

		public UnitOfWork(AppDbContext context)
		{
			_context = context;
			Projects = new GenericRepository<Project>(context);
			Skills = new GenericRepository<Skill>(context);
			Profile = new GenericRepository<Profile>(context);
		}

		public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

		public void Dispose() => _context.Dispose();
	}
}
