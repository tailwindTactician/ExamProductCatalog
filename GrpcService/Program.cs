using Application.Interfaces;
using Application.Services;
using Microsoft.EntityFrameworkCore;
using GrpcService.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
var builder = WebApplication.CreateBuilder(args);

// -------------------------
// Настройка PostgreSQL через EF Core
// -------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// -------------------------
// Регистрация репозиториев и сервисов
// -------------------------
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// -------------------------
// AutoMapper
// -------------------------
builder.Services.AddAutoMapper(typeof(Application.Mappings.ProductProfile));

// -------------------------
// gRPC
// -------------------------
builder.Services.AddGrpc();

var app = builder.Build();

// -------------------------
// Маршруты gRPC
// -------------------------
app.MapGrpcService<ProductGrpcService>();
app.MapGet("/", () => "Use a gRPC client to communicate with the server.");

app.Run();