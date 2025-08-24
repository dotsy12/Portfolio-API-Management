using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Core.DTOs;
using Portfolio.Core.Models;
using Portfolio.Core.Services;

namespace Portfolio.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProjectsController : ControllerBase
	{
		private readonly ProjectService _projectService;
		private readonly IMapper _mapper;

		public ProjectsController(ProjectService projectService, IMapper mapper)
		{
			_projectService = projectService;
			_mapper = mapper;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var projects = await _projectService.GetAllAsync();
			var projectDtos = _mapper.Map<IEnumerable<ProjectDto>>(projects);
			return Ok(projectDtos);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var project = await _projectService.GetByIdAsync(id);
			if (project == null) return NotFound();

			var projectDto = _mapper.Map<ProjectDto>(project);
			return Ok(projectDto);
		}

		[HttpPost]
		
		public async Task<IActionResult> Create(CreateProjectDto createDto)
		{
			var project = _mapper.Map<Project>(createDto);
			await _projectService.AddAsync(project);

			var createdDto = _mapper.Map<ProjectDto>(project);
			return CreatedAtAction(nameof(GetById), new { id = project.Id }, createdDto);
		}


		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, UpdateProjectDto updateDto)
		{
			if (id != updateDto.Id) return BadRequest();

			var project = _mapper.Map<Project>(updateDto);
			await _projectService.UpdateAsync(project);
			return NoContent();
		}


		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			await _projectService.DeleteAsync(id);
			return NoContent();
		}
	}
}
