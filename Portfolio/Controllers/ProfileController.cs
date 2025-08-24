using Microsoft.AspNetCore.Mvc;

using Portfolio.Core.Models;
using Portfolio.Core.Services;

namespace Portfolio.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProfileController : ControllerBase
	{
		private readonly ProfileService _profileService;

		public ProfileController(ProfileService profileService)
		{
			_profileService = profileService;
		}

		[HttpGet]
		public async Task<IActionResult> GetProfile()
		{
			var profile = await _profileService.GetProfileAsync();
			if (profile == null) return NotFound("Profile not initialized");
			return Ok(profile);
		}

		[HttpPost("init")]
		public async Task<IActionResult> Initialize(Profile profile)
		{
			await _profileService.InitializeProfileAsync(profile);
			return Ok("Profile initialized");
		}

		[HttpPut]
		public async Task<IActionResult> Update(Profile profile)
		{
			await _profileService.UpdateProfileAsync(profile);
			return NoContent();
		}
	}
}
