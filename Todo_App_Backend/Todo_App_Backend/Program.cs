using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Reflection;
using Todo_App_Backend.Data;
using Todo_App_Backend.Interfaces;
using Todo_App_Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddCors(options => { options.AddPolicy("AllowAll", policy => {
    policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    }); 
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
