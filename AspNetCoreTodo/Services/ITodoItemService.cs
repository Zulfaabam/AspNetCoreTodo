public interface ITodoItemService
{
  Task<TodoItem[]> GetIncompleteItemsAsync();
}