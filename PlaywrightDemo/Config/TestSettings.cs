namespace PlaywrightDemo.Config;

public static class TestSettings
{
    public static string TodoAppUrl =>
        Environment.GetEnvironmentVariable("TODO_APP_URL") ?? "https://demo.playwright.dev/todomvc";

    public static string ReqResBaseUrl =>
        Environment.GetEnvironmentVariable("REQRES_BASE_URL") ?? "https://reqres.in/api";

    public static string SauceDemoUrl =>
        Environment.GetEnvironmentVariable("SAUCEDEMO_URL") ?? "https://www.saucedemo.com";
}
