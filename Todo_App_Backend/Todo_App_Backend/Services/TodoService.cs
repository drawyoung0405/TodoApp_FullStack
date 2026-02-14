using Microsoft.EntityFrameworkCore;
using Todo_App_Backend.Data;
using Todo_App_Backend.Interfaces;
using Todo_App_Backend.Models;

namespace Todo_App_Backend.Services
{
    public class TodoService : ITodoService
    {
        private readonly AppDbContext _context;
        public TodoService(AppDbContext context) { 
        _context = context;
        }
        public async Task<IEnumerable<TodoItem>> GetAllAsync() { 
        return await _context.Todos.OrderByDescending(x => x.CreatedAt).ToListAsync();
        }
    }
}
