using Microsoft.Playwright.NUnit;
using PlaywrightDemo.Pages;

namespace PlaywrightDemo.Tests.UI;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class TodoTests : PageTest
{
    private TodoPage _todoPage = null!;

    [SetUp]
    public async Task SetUp()
    {
        _todoPage = new TodoPage(Page);
        await _todoPage.GotoAsync();
    }

    [Test]
    public async Task AddingTodo_ShouldAppearInList()
    {
        await _todoPage.AddTodoAsync("Buy milk");

        await Expect(_todoPage.GetTodoItem("Buy milk")).ToBeVisibleAsync();
    }

    [Test]
    public async Task CompletingTodo_ShouldMarkItAsCompleted()
    {
        await _todoPage.AddTodoAsync("Walk the dog");
        await _todoPage.ToggleTodoAsync("Walk the dog");

        Assert.That(await _todoPage.IsTodoCompletedAsync("Walk the dog"), Is.True);
    }

    [Test]
    public async Task FilteringActive_ShouldHideCompletedTodos()
    {
        await _todoPage.AddTodoAsync("Task 1");
        await _todoPage.AddTodoAsync("Task 2");
        await _todoPage.ToggleTodoAsync("Task 1");

        await _todoPage.FilterByAsync("Active");

        await Expect(_todoPage.GetTodoItem("Task 1")).ToBeHiddenAsync();
        await Expect(_todoPage.GetTodoItem("Task 2")).ToBeVisibleAsync();
    }
}
