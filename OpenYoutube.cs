#:package xunit@2.9
#:package Microsoft.NET.Test.Sdk@17.*
#:package Microsoft.Playwright.Xunit@1.*

// 2. Bring in your namespaces
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Xunit;
public class Tests : PageTest
{
    [Fact]
    public async Task MyTest()
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(new()
        {
            Headless = false,
            SlowMo = 800
        });

        var page = await browser.NewPageAsync(new()
        {
            ViewportSize = new ViewportSize { Width = 1280, Height = 800 }
        });
        await page.GotoAsync("https://www.youtube.com/");
        await page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).ClickAsync();
        await page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).FillAsync("C #");
        await page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).PressAsync("Enter");
        await page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).FillAsync("dotnet");
        await page.GetByRole(AriaRole.Combobox, new() { Name = "Search" }).PressAsync("Enter");
    }
};
//Console.WriteLine("Running Tests");