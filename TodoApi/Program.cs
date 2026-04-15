using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Middleware;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Servisler ───────────────────────────────────────────────────────────────

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Veritabanı: SQLite tercih ettik — kurulum gerektirmez, geliştirme ortamında pratiktir.
// Production'da bağlantı dizesini appsettings.json'dan okur; gerekirse MSSQL/Postgres'e geçiş kolayıdır.
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=todo.db"));

// Scoped: DbContext ile aynı istek ömrünü paylaşır. Singleton olsaydı captive dependency sorununa yol açardı.
builder.Services.AddScoped<ITodoService, TodoService>();

// CORS — frontend'in farklı origin'den (ör. localhost:5173) erişimine izin ver
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins(
                "http://localhost:5173",  // Vite dev server
                "http://localhost:3000",  // CRA / diğer
                "http://127.0.0.1:5500"   // VS Code Live Server
            )
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// ── Veritabanını otomatik migrate et ────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Migration olmadan şema oluşturur; üretimde Migrate() tercih edilir
}

// ── Middleware Pipeline ──────────────────────────────────────────────────────
// Sıralama önemli: exception handler en dışta olmalı ki tüm hataları yakalayabilsin.

app.UseMiddleware<GlobalExceptionHandlerMiddleware>(); // Bonus: global hata yönetimi
app.UseMiddleware<RequestLoggingMiddleware>();          // Her isteği logla


app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();

// Partial class — integration testlerde WebApplicationFactory<Program> için gerekli
public partial class Program { }
