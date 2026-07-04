public interface ITodoItemService
{
  Task<TodoItem[]> GetIncompleteItemsAsync();
  Task<bool> AddItemAsync(TodoItem newItem);
}