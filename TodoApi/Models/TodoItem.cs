namespace TodoApi.Models;

public class TodoItem
{
    public int Id { get; set; }

    // Görev başlığı — zorunlu alan
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsCompleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }
}
