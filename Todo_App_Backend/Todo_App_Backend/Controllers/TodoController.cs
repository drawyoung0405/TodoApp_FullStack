using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Todo_App_Backend.Interfaces;
using Todo_App_Backend.Models;

namespace Todo_App_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;
        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var todos = await _todoService.GetAllAsync();
            return Ok(todos);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var todo = await _todoService.GetTodoItemAsync(id);
            if (todo == null) { return NotFound(); }
            return Ok(todo);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTaskById(int id)
        {
            var result = await _todoService.DeleteAsync(id);
            if (!result) { return NotFound(); }
            return NoContent();
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TodoItem item)
        {
            if (item == null) return BadRequest("Data is not valid");
            var createdItem = await _todoService.CreateAsync(item);
            return CreatedAtAction(nameof(GetById), new { id = createdItem.Id }, createdItem);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TodoItem item)
        {
            if (item == null || id != item.Id) return BadRequest("Data is not valid");
            var existingItem = await _todoService.GetTodoItemAsync(id);
            if (existingItem == null) return NotFound();
            var updatedItem = await _todoService.UpdateAsync(id, item);
            return Ok(updatedItem);
        }

    }
}
