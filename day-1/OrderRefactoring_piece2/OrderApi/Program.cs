using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using OrderApi.Infrastructure;
using OrderApi.Repositories;
using OrderApi.Services;
using OrderApi.Services.Discounts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseInMemoryDatabase(builder.Configuration["DatabaseName"] ?? "orders"));
builder.Services.AddAuthorization();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddSingleton<IDiscountStrategy, Save10CouponDiscount>();
builder.Services.AddSingleton<IDiscountStrategy, Save20CouponDiscount>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddExceptionHandler<OrderExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
