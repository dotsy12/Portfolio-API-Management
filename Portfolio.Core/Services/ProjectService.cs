
using Portfolio.Core.Interfaces;
using Portfolio.Core.Models;

namespace Portfolio.Core.Services
{
	public class ProjectService
	{
		private readonly IUnitOfWork _unitOfWork;

		public ProjectService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		public async Task<IEnumerable<Project>> GetAllAsync()
		{
			return await _unitOfWork.Projects.GetAllAsync(p => p.ProjectSkills);
		}

		public async Task<Project?> GetByIdAsync(int id)
		{
			var projects = await _unitOfWork.Projects.GetAllAsync(p => p.ProjectSkills);
			return projects.FirstOrDefault(p => p.Id == id);
		}

		public async Task AddAsync(Project project)
		{
			await _unitOfWork.Projects.AddAsync(project);
			await _unitOfWork.CompleteAsync();
		}

		public async Task UpdateAsync(Project project)
		{
			_unitOfWork.Projects.Update(project);
			await _unitOfWork.CompleteAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var project = await _unitOfWork.Projects.GetByIdAsync(id);
			if (project != null)
			{
				_unitOfWork.Projects.Delete(project);
				await _unitOfWork.CompleteAsync();
			}
		}
	}
}
