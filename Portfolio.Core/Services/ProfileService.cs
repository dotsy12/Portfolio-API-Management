
using Portfolio.Core.Interfaces;
using Portfolio.Core.Models;

namespace Portfolio.Core.Services
{
	public class ProfileService
	{
		private readonly IUnitOfWork _unitOfWork;

		public ProfileService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		// Get the only profile (id=1)
		public async Task<Profile?> GetProfileAsync()
		{
			return await _unitOfWork.Profile.GetByIdAsync(1);
		}

		// Update existing profile (always id=1)
		public async Task UpdateProfileAsync(Profile profile)
		{
			var existing = await _unitOfWork.Profile.GetByIdAsync(1);
			if (existing != null)
			{
				existing.FullName = profile.FullName;
				existing.Intro = profile.Intro;
				existing.Bio = profile.Bio;

				_unitOfWork.Profile.Update(existing);
				await _unitOfWork.CompleteAsync();
			}
		}

		// Create if not exists (only once)
		public async Task InitializeProfileAsync(Profile profile)
		{
			var existing = await _unitOfWork.Profile.GetByIdAsync(1);
			if (existing == null)
			{
				profile.Id = 1; // enforce single row
				await _unitOfWork.Profile.AddAsync(profile);
				await _unitOfWork.CompleteAsync();
			}
		}
	}
}
