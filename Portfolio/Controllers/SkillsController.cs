using Microsoft.AspNetCore.Mvc;
using Portfolio.Core.Models;
using Portfolio.Core.Services;
using Portfolio.Core.DTOs;
using AutoMapper;

namespace Portfolio.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class SkillsController : ControllerBase
	{
		private readonly SkillService _skillService;
		private readonly IMapper _mapper;

		public SkillsController(SkillService skillService, IMapper mapper)
		{
			_skillService = skillService;
			_mapper = mapper;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var skills = await _skillService.GetAllAsync();
			var skillDtos = _mapper.Map<IEnumerable<SkillDto>>(skills);
			return Ok(skillDtos);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var skill = await _skillService.GetByIdAsync(id);
			if (skill == null) return NotFound();
			return Ok(_mapper.Map<SkillDto>(skill));
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateSkillDto dto)
		{
			var skill = _mapper.Map<Skill>(dto);
			await _skillService.AddAsync(skill);
			var skillDto = _mapper.Map<SkillDto>(skill);

			return CreatedAtAction(nameof(GetById), new { id = skill.Id }, skillDto);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, UpdateSkillDto dto)
		{
			if (id != dto.Id) return BadRequest();

			var skill = _mapper.Map<Skill>(dto);
			await _skillService.UpdateAsync(skill);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			await _skillService.DeleteAsync(id);
			return NoContent();
		}
	}
}
