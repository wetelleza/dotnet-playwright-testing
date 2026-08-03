using PlaywrightDemo.Fixtures;
using PlaywrightDemo.Pages;
using Reqnroll;

namespace PlaywrightDemo.StepDefinitions.UI;

[Binding]
public class TodoSteps
{
    private readonly PlaywrightDriver _driver;
    private TodoPage _todoPage = null!;

    public TodoSteps(PlaywrightDriver driver)
    {
        _driver = driver;
    }

    [Given("I open the todo app")]
    public async Task GivenIOpenTheTodoApp()
    {
        _todoPage = new TodoPage(_driver.Page);
        await _todoPage.GotoAsync();
    }

    [When(@"I add a todo ""(.*)""")]
    public async Task WhenIAddATodo(string text) => await _todoPage.AddTodoAsync(text);

    [When(@"I mark ""(.*)"" as completed")]
    public async Task WhenIMarkAsCompleted(string text) => await _todoPage.ToggleTodoAsync(text);

    [When(@"I filter by ""(.*)""")]
    public async Task WhenIFilterBy(string filter) => await _todoPage.FilterByAsync(filter);

    [Then(@"""(.*)"" should be visible in the list")]
    public async Task ThenShouldBeVisible(string text) =>
        Assert.That(await _todoPage.GetTodoItem(text).IsVisibleAsync(), Is.True);

    [Then(@"""(.*)"" should not be visible in the list")]
    public async Task ThenShouldNotBeVisible(string text) =>
        Assert.That(await _todoPage.GetTodoItem(text).IsVisibleAsync(), Is.False);

    [Then(@"""(.*)"" should be marked as completed")]
    public async Task ThenShouldBeCompleted(string text) =>
        Assert.That(await _todoPage.IsTodoCompletedAsync(text), Is.True);
}
