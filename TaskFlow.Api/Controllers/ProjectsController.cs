using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.DTOs.Projects;
using TaskFlow.Application.Interfaces.Services;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetById(int id) => Ok(await _projectService.GetByIdAsync(id));

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetAll() => Ok(await _projectService.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Create(CreateProjectDto dto)
        {
            var project = await _projectService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
        }


        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(int id, Project updatedProject)
        //{
        //    if (id != updatedProject.Id)
        //        return BadRequest();

        //    var project = await _context.Projects.FindAsync(id);
        //    if (project == null)
        //        return NotFound();

        //    project.Name = updatedProject.Name;
        //    project.Description = updatedProject.Description;

        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var project = await _context.Projects.FindAsync(id);
        //    if (project == null)
        //        return NotFound();

        //    _context.Projects.Remove(project);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}
    }
}
