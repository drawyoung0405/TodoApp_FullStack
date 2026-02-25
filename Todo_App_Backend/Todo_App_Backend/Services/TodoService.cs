using Microsoft.EntityFrameworkCore;
using Todo_App_Backend.Data;
using Todo_App_Backend.Interfaces;
using Todo_App_Backend.Models;

namespace Todo_App_Backend.Services
{
    public class TodoService : ITodoService
    {
        private readonly AppDbContext _context;
        public TodoService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<TodoItem>> GetAllAsync()
        {
            return await _context.Todos.OrderByDescending(x => x.CreatedAt).ToListAsync();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null) { return false; }
            _context.Todos.Remove(todo);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
        public async Task<TodoItem?> GetTodoItemAsync(int id)
        {
            var todo = await _context.Todos.FindAsync(id);
            return todo;
        }
        public async Task<TodoItem> CreateAsync(TodoItem item)
        {
            item.CreatedAt = DateTime.Now;
            _context.Todos.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }
        public async Task<bool> UpdateAsync(int id, TodoItem item)
        {
            var existingTodo = await _context.Todos.FindAsync(id);
            if (existingTodo == null) { return false; }
            existingTodo.Title = item.Title;
            existingTodo.IsCompleted = item.IsCompleted;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
