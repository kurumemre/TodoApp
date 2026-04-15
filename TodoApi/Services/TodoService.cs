using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Services;

// Scoped lifetime tercih ettik çünkü DbContext ile aynı yaşam döngüsünü paylaşması gerekiyor.
// Singleton kullansaydık DbContext'in scope dışına taşması (captive dependency) sorununa yol açardı.
public class TodoService : ITodoService
{
    private readonly AppDbContext _db;

    public TodoService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        // En yeni görevler önce gelsin
        return await _db.TodoItems
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<TodoItem?> GetByIdAsync(int id)
    {
        return await _db.TodoItems.FindAsync(id);
    }

    public async Task<TodoItem> CreateAsync(CreateTodoDto dto)
    {
        var item = new TodoItem
        {
            Title = dto.Title,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        _db.TodoItems.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<TodoItem?> UpdateAsync(int id, UpdateTodoDto dto)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item is null) return null;

        item.Title = dto.Title;
        item.Description = dto.Description;

        // Tamamlandı olarak işaretleniyorsa timestamp kaydedelim
        if (dto.IsCompleted && !item.IsCompleted)
            item.CompletedAt = DateTime.UtcNow;
        else if (!dto.IsCompleted)
            item.CompletedAt = null;

        item.IsCompleted = dto.IsCompleted;

        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item is null) return false;

        _db.TodoItems.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }
}
