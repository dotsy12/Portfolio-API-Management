using Portfolio.Core.Models;
using System.Linq.Expressions;
namespace Portfolio.Core.Interfaces
{
	public interface IGenericRepository<T> where T : class
	{
		Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);
		Task<T?> GetByIdAsync(int id);
		Task AddAsync(T entity);
		void Update(T entity);
		void Delete(T entity);
	}
}
