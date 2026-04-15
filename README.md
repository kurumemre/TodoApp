# Mini Görev Yönetimi API + Arayüzü

ASP.NET Core 8 tabanlı CRUD API ve React + Vite tabanlı arayüz.

---

## Hızlı Başlangıç

### Gereksinimler
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Modern bir tarayıcı (frontend için)

### Backend'i Çalıştırma

```bash
cd TodoApi
dotnet run
```

API `http://localhost:5000` adresinde çalışır.  
Swagger UI: `http://localhost:5000/swagger`

> Veritabanı (`todo.db`) ilk çalıştırmada otomatik oluşturulur.

### Frontend'i Çalıştırma

```bash
cd frontend
npm install
npm run dev
```

Uygulama `http://localhost:5173` adresinde açılır.

> **Not:** Frontend, API'nin `http://localhost:5000` adresinde çalıştığını varsayar.  
> Farklı bir port kullanıyorsanız `src/api.js` içindeki `BASE` değişkenini güncelleyin.

### Testleri Çalıştırma

```bash
cd TodoApi.Tests
dotnet test
```

---

## API Uç Noktaları

Tüm endpoint'ler `/api/todo` prefix'i altında, JSON formatında çalışır.

| Metot    | Endpoint          | Açıklama | Başarılı Yanıt |
|----------|-------------------|----------|----------------|
| `GET`    | `/api/todo`       | Tüm görevleri tarihe göre azalan sırada döner | `200 OK` + dizi |
| `GET`    | `/api/todo/{id}`  | Belirtilen ID'ye sahip görevi döner | `200 OK` / `404` |
| `POST`   | `/api/todo`       | Yeni görev oluşturur | `201 Created` + Location header |
| `PUT`    | `/api/todo/{id}`  | Başlık, açıklama ve tamamlanma durumunu günceller | `200 OK` / `404` |
| `DELETE` | `/api/todo/{id}`  | Görevi kalıcı olarak siler | `204 No Content` / `404` |

**POST — istek gövdesi:**
```json
{ "title": "Markete git", "description": "Süt ve ekmek al" }
```

**PUT — istek gövdesi** (`isCompleted: true` gönderildiğinde `completedAt` otomatik set edilir):
```json
{ "title": "Markete git", "description": "Süt ve ekmek al", "isCompleted": true }
```

---

## Proje Yapısı

```
TodoApp/
├── TodoApi/
│   ├── Controllers/        # HTTP katmanı — yalnızca routing ve response
│   ├── Services/           # İş mantığı (ITodoService + TodoService)
│   ├── Models/             # TodoItem entity + DTO'lar
│   ├── Data/               # AppDbContext (EF Core)
│   ├── Middleware/         # RequestLogging + GlobalExceptionHandler
│   └── Program.cs          # DI, pipeline, CORS yapılandırması
├── TodoApi.Tests/          # xUnit birim testleri (TodoService)
└── frontend/
    ├── src/
│       ├── components/     # TodoForm, TodoItem bileşenleri
│       ├── App.jsx
│       ├── App.module.css
│       ├── api.js          # Fetch yardımcısı
│       └── main.jsx
│   ├── index.html
│   └── package.json
```

---

## Teknoloji Tercihleri ve Gerekçeler

### SQLite + EF Core
Herhangi bir kurulum gerektirmeden çalışır; geliştirme ve demo ortamları için idealdir. EF Core soyutlaması sayesinde bağlantı dizesini değiştirerek MSSQL veya PostgreSQL'e geçiş trivial hale gelir.

### Servis Lifetime: `Scoped`
`TodoService`, `AddScoped<ITodoService, TodoService>()` ile kaydedildi. `DbContext` varsayılan olarak `Scoped` yaşam döngüsüne sahiptir; servisimizi de `Scoped` yaparak her HTTP isteğinde aynı `DbContext` örneğini paylaşmasını sağladık. `Singleton` kullansaydık "captive dependency" sorunuyla karşılaşırdık.

### React + Vite Frontend
Component bazlı yapı sayesinde form, liste ve her görev öğesi ayrı bileşenlerde tutuldu. Harici state kütüphanesi yerine useState / useEffect yeterli oldu. CSS Modules ile stil çakışmaları engellendi.

### Middleware Sıralaması
`GlobalExceptionHandlerMiddleware` → `RequestLoggingMiddleware` → uygulama. Exception handler en dışta olmalıdır ki herhangi bir katmanda fırlatılan hataları yakalayabilsin.

---

## Bonus Özellikler

- **Global Exception Handler:** Yakalanmamış tüm exception'lar merkezi olarak işlenir; development modunda detay gösterilir, production'da gizlenir.
- **Unit Testler:** `TodoService`'in tüm CRUD metodları xUnit + FluentAssertions + InMemory DB ile test edilmiştir.
