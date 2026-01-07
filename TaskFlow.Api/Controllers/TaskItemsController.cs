using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.DTOs.Tasks;
using TaskFlow.Application.Interfaces.Services;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskItemsController : Controller
    {
        private readonly ITaskItemService _taskService;

        public TaskItemsController(ITaskItemService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItemDto>> GetById(int id) => Ok(await _taskService.GetByIdAsync(id));

        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetByProject(int projectId) => Ok(await _taskService.GetByProjectAsync(projectId));

        [HttpPost]
        public async Task<ActionResult<TaskItemDto>> Create(CreateTaskItemDto dto)
        {
            var task = await _taskService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll()
        //{
        //    return await _context.Tasks
        //        .Include(t => t.Project)
        //        .ThenInclude(p => p.Owner)
        //        .ToListAsync();
        //}

        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(int id, TaskItem updatedTask)
        //{
        //    if (id != updatedTask.Id)
        //        return BadRequest();

        //    var task = await _context.Tasks.FindAsync(id);
        //    if (task == null)
        //        return NotFound();

        //    task.Title = updatedTask.Title;
        //    task.Description = updatedTask.Description;

        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var task = await _context.Tasks.FindAsync(id);
        //    if (task == null)
        //        return NotFound();

        //    _context.Tasks.Remove(task);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}
    }
}
