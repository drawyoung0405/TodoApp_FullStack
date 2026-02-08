namespace Todo_App_Backend.Data;
using Microsoft.EntityFrameworkCore;
using Todo_App_Backend.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<TodoItem> Todos { get; set; }
}

