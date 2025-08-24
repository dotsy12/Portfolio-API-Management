
using Portfolio.Core.Models;

namespace Portfolio.Core.Interfaces
{

	public interface IUnitOfWork : IDisposable
	{
		IGenericRepository<Project> Projects { get; }
		IGenericRepository<Skill> Skills { get; }
		IGenericRepository<Profile> Profile { get; }

		Task<int> CompleteAsync();
	}

}
