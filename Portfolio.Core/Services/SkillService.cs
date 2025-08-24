
using Portfolio.Core.Interfaces;
using Portfolio.Core.Models;

namespace Portfolio.Core.Services
{
	public class SkillService
	{
		private readonly IUnitOfWork _unitOfWork;

		public SkillService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		public async Task<IEnumerable<Skill>> GetAllAsync()
		{
			return await _unitOfWork.Skills.GetAllAsync();
		}

		public async Task<Skill?> GetByIdAsync(int id)
		{
			return await _unitOfWork.Skills.GetByIdAsync(id);
		}

		public async Task AddAsync(Skill skill)
		{
			await _unitOfWork.Skills.AddAsync(skill);
			await _unitOfWork.CompleteAsync();
		}

		public async Task UpdateAsync(Skill skill)
		{
			_unitOfWork.Skills.Update(skill);
			await _unitOfWork.CompleteAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var skill = await _unitOfWork.Skills.GetByIdAsync(id);
			if (skill != null)
			{
				_unitOfWork.Skills.Delete(skill);
				await _unitOfWork.CompleteAsync();
			}
		}
	}
}
