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

    _context.Items.Add(newItem);

    int saveResult = await _context.SaveChangesAsync();

    return saveResult == 1;
  }

  public async Task<bool> MarkDoneAsync(Guid id)
  {
    TodoItem? item = await _context.Items
      .Where(item => item.Id == id)
      .SingleOrDefaultAsync();

    if (item == null) return false;

    item.IsDone = true;

    int saveResult = await _context.SaveChangesAsync();

    return saveResult == 1;
  }
}