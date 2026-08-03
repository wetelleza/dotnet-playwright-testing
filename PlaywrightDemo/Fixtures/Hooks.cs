using Reqnroll;

namespace PlaywrightDemo.Fixtures;

[Binding]
public class Hooks
{
    private readonly PlaywrightDriver _driver;

    public Hooks(PlaywrightDriver driver)
    {
        _driver = driver;
    }

    [BeforeScenario("@ui")]
    public async Task BeforeUiScenario()
    {
        await _driver.InitializeAsync();
    }

    [AfterScenario("@ui")]
    public async Task AfterUiScenario()
    {
        await _driver.DisposeAsync();
    }
}
