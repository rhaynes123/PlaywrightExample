#:package Microsoft.Playwright@1.*
#:package xunit@2.9
#:property JsonSerializerIsReflectionEnabledByDefault=true

using Microsoft.Playwright;
using Xunit;

await new Tests().MyTest();

public class Tests
{
    public async Task MyTest()
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(new()
        {
            Headless = false,
            SlowMo = 800
        });

        var Page = await browser.NewPageAsync(new()
        {
            ViewportSize = new ViewportSize { Width = 1280, Height = 800 }
        });
        
        await Page.GotoAsync("https://www.youtube.com/");
        await Page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).ClickAsync();
        await Page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).FillAsync("C #");
        await Page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).PressAsync("Enter");
        await Page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).FillAsync("dotnet");
        await Page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).PressAsync("Enter");
        await Page.WaitForURLAsync("**search_query=dotnet**");

        Assert.Contains("dotnet", await Page.TitleAsync());
    }
};