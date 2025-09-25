
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using TaskManagerAPI.Data;
using TaskManagerAPI.Models;
/*
* Controller setup
* -enables automatic request validation, error handling and json binding
* defines url path 

*/
namespace TaskManagerAPI.Controllers
{

    /*
    * Dependency Injection ASP.NET Core injects my TaskDbContext automatically *registered in program.cs*
    * _context is now the bridge to my database 
    */
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly TaskDbContext _context;

        public TaskController(TaskDbContext context)
        {
            _context = context;
        }


        [HttpGet] // route GET, gets all tasks
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks() =>
        await _context.Tasks.ToListAsync();

        [HttpGet("{id}")]// route, gets one task by id 
        public async Task<ActionResult<TaskItem>> GetTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            return task;

        }

        [HttpPost] // route POST, creates new Task, 
        public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]// route PUT, replaces task with new values 
        public async Task<IActionResult> UpdateTask(int id, TaskItem task)
        {
            if (id != task.Id) return BadRequest();
            _context.Entry(task).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();


        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();

        }


    }
}