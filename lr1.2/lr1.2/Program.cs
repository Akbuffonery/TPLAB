var builder = WebApplication.CreateBuilder(args);

// Добавляем контроллеры с представлениями
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Настраиваем маршрутизацию
app.UseRouting();

// ВАЖНО: Правильная настройка маршрута по умолчанию
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calculator}/{action=Index}/{id?}"); // Изменено с Home на Calculator

app.Run();