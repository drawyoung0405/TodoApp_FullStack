using Todo_App_Backend.Models;

namespace Todo_App_Backend.Interfaces
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoItem>> GetAllAsync();
        //Task<TodoItem?> GetByIdAsync(int id);
        //Task<TodoItem> CreateAsync(TodoItem item);
        //Task<bool> UpdateAsync(int id, TodoItem item);
        //Task<bool> DeleteAsync(int id);
    }
}
