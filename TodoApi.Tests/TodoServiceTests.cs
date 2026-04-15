using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Tests;

// Her test için temiz bir InMemory veritabanı kullanıyoruz — birbirini etkilemesin
public class TodoServiceTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // benzersiz isim
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddItemToDatabase()
    {
        // Arrange
        using var db = CreateDb();
        var service = new TodoService(db);
        var dto = new CreateTodoDto("Test görevi", "Açıklama");

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        result.Title.Should().Be("Test görevi");
        result.IsCompleted.Should().BeFalse();

        var inDb = await db.TodoItems.FindAsync(result.Id);
        inDb.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllItems()
    {
        // Arrange
        using var db = CreateDb();
        var service = new TodoService(db);
        await service.CreateAsync(new CreateTodoDto("Görev 1", null));
        await service.CreateAsync(new CreateTodoDto("Görev 2", null));

        // Act
        var items = await service.GetAllAsync();

        // Assert
        items.Should().HaveCount(2);
    }

    [Fact]
    public async Task UpdateAsync_ShouldMarkItemAsCompleted()
    {
        // Arrange
        using var db = CreateDb();
        var service = new TodoService(db);
        var created = await service.CreateAsync(new CreateTodoDto("Tamamlanacak görev", null));

        // Act
        var updateDto = new UpdateTodoDto(created.Title, created.Description, IsCompleted: true);
        var updated = await service.UpdateAsync(created.Id, updateDto);

        // Assert
        updated.Should().NotBeNull();
        updated!.IsCompleted.Should().BeTrue();
        updated.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveItem()
    {
        // Arrange
        using var db = CreateDb();
        var service = new TodoService(db);
        var created = await service.CreateAsync(new CreateTodoDto("Silinecek görev", null));

        // Act
        var result = await service.DeleteAsync(created.Id);

        // Assert
        result.Should().BeTrue();
        var inDb = await db.TodoItems.FindAsync(created.Id);
        inDb.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistentId_ShouldReturnFalse()
    {
        // Arrange
        using var db = CreateDb();
        var service = new TodoService(db);

        // Act
        var result = await service.DeleteAsync(9999);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ShouldReturnNull()
    {
        // Arrange
        using var db = CreateDb();
        var service = new TodoService(db);

        // Act
        var result = await service.GetByIdAsync(9999);

        // Assert
        result.Should().BeNull();
    }
}
