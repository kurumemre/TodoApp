using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly ITodoService _todoService;

    // DI: Controller somut sınıfa değil ITodoService arayüzüne bağımlı
    public TodoController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    // GET api/todo
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetAll()
    {
        var items = await _todoService.GetAllAsync();
        return Ok(items);
    }

    // GET api/todo/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoItem>> GetById(int id)
    {
        var item = await _todoService.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    // POST api/todo
    [HttpPost]
    public async Task<ActionResult<TodoItem>> Create([FromBody] CreateTodoDto dto)
    {
        var item = await _todoService.CreateAsync(dto);
        // 201 Created + Location header
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    // PUT api/todo/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TodoItem>> Update(int id, [FromBody] UpdateTodoDto dto)
    {
        var updated = await _todoService.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE api/todo/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _todoService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
