using TodoApi.Models;

namespace TodoApi.Services;

// Servis sözleşmesi — controller somut implementasyona değil, bu arayüze bağımlı
public interface ITodoService
{
    Task<IEnumerable<TodoItem>> GetAllAsync();
    Task<TodoItem?> GetByIdAsync(int id);
    Task<TodoItem> CreateAsync(CreateTodoDto dto);
    Task<TodoItem?> UpdateAsync(int id, UpdateTodoDto dto);
    Task<bool> DeleteAsync(int id);
}
