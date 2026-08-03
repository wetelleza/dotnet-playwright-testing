using Microsoft.Playwright;
using PlaywrightDemo.Config;

namespace PlaywrightDemo.Pages;

public class TodoPage
{
    public static string Url => TestSettings.TodoAppUrl;

    private readonly IPage _page;

    private ILocator NewTodoInput => _page.GetByPlaceholder("What needs to be done?");
    private ILocator TodoItems => _page.GetByTestId("todo-item");
    private ILocator ClearCompletedButton => _page.GetByRole(AriaRole.Button, new() { Name = "Clear completed" });

    public TodoPage(IPage page)
    {
        _page = page;
    }

    public async Task GotoAsync()
    {
        await _page.GotoAsync(Url);
    }

    public async Task AddTodoAsync(string text)
    {
        await NewTodoInput.FillAsync(text);
        await NewTodoInput.PressAsync("Enter");
    }

    public ILocator GetTodoItem(string text) => TodoItems.Filter(new() { HasText = text });

    public async Task ToggleTodoAsync(string text)
    {
        await GetTodoItem(text).GetByRole(AriaRole.Checkbox).ClickAsync();
    }

    public async Task<bool> IsTodoCompletedAsync(string text)
    {
        var classAttr = await GetTodoItem(text).GetAttributeAsync("class");
        return classAttr?.Contains("completed") ?? false;
    }

    public async Task FilterByAsync(string filter)
    {
        await _page.GetByRole(AriaRole.Link, new() { Name = filter }).ClickAsync();
    }

    public async Task ClearCompletedAsync()
    {
        await ClearCompletedButton.ClickAsync();
    }

    public async Task<int> GetVisibleItemCountAsync()
    {
        return await TodoItems.CountAsync();
    }
}
