using AspNetCoreTodo.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

public class TodoItemService : ITodoItemService
{
  private readonly ApplicationDbContext _context;

  public TodoItemService(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<TodoItem[]> GetIncompleteItemsAsync(IdentityUser user)
  {
    return await _context.Items
      .Where(item => item.IsDone == false && item.UserId == user.Id)
      .ToArrayAsync();
  }

  public async Task<bool> AddItemAsync(TodoItem newItem, IdentityUser user)
  {
    newItem.Id = Guid.NewGuid();
    newItem.IsDone = false;
    newItem.UserId = user.Id;

    if (newItem.DueAt == null)
    {
      newItem.DueAt = DateTimeOffset.Now.AddDays(3);
    }

    _context.Items.Add(newItem);

    int saveResult = await _context.SaveChangesAsync();

    return saveResult == 1;
  }

  public async Task<bool> MarkDoneAsync(Guid id, IdentityUser user)
  {
    TodoItem? item = await _context.Items
      .Where(item => item.Id == id && item.UserId == user.Id)
      .SingleOrDefaultAsync();

    if (item == null) return false;

    item.IsDone = true;

    int saveResult = await _context.SaveChangesAsync();

    return saveResult == 1;
  }
}