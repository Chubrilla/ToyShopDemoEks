using Microsoft.EntityFrameworkCore;
using ToyShop.Data;
using ToyShop.Models;
using ToyShop.Repositories;
using ToyShop.Services;

var builder = WebApplication.CreateBuilder(args);

// База данных
builder.Services.AddDbContext<ToyShopContext>(options =>
    options.UseSqlite("Data Source=toy_shop.db"));

// Репозитории
builder.Services.AddScoped<IRepository<Toy>, ToyRepository>();
builder.Services.AddScoped<IRepository<Client>, ClientRepository>();
builder.Services.AddScoped<IRepository<Order>, OrderRepository>();

// Сервисы
builder.Services.AddScoped<ToyService>();
builder.Services.AddScoped<ClientService>();     
builder.Services.AddScoped<OrderService>();

builder.Services.AddControllers();
builder.Services.AddCors();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Минимальный middleware
app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
app.UseStaticFiles(); // Важно для wwwroot
app.MapControllers();
app.MapFallbackToFile("index.html"); // Для фронтенда

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ToyShopContext>();
    dbContext.Database.EnsureCreated(); 
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseStaticFiles();
app.UseRouting();

// Маршрутизация
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Toys}/{action=Index}/{id?}");

app.Run();