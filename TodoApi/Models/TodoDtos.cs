using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

// Yeni görev oluşturmak için kullanılan DTO — ID gibi alanların client'tan gelmesini önler
public record CreateTodoDto(
    [Required, MinLength(1), MaxLength(200)] string Title,
    string? Description
);

// Güncelleme için DTO — IsCompleted de değiştirilebilir
public record UpdateTodoDto(
    [Required, MinLength(1), MaxLength(200)] string Title,
    string? Description,
    bool IsCompleted
);
