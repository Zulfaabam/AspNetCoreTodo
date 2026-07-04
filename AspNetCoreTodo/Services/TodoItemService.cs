using AspNetCoreTodo.Data;
using Microsoft.EntityFrameworkCore;

public class TodoItemService : ITodoItemService
{
  private readonly ApplicationDbContext _context;

  public TodoItemService(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<TodoItem[]> GetIncompleteItemsAsync()
  {
    return await _context.Items.Where(item => item.IsDone == false).ToArrayAsync();
  }

  public async Task<bool> AddItemAsync(TodoItem newItem)
  {
    newItem.Id = Guid.NewGuid();
    newItem.IsDone = false;
    newItem.DueAt = DateTimeOffset.Now.AddDays(3);

    _context.Items.Add(newItem);

    int saveResult = await _context.SaveChangesAsync();

    return saveResult == 1;
  }
}