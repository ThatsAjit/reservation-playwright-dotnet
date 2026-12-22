using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace HotelTests.Pages;

/// <summary>Front-page location and footer, the contact form's thank-you, and the admin Branding, Report and Messages pages.</summary>
public class HotelInfoPage : BasePage
{
    private static readonly Dictionary<string, string> AdminPaths = new()
    {
        ["Rooms"] = "/admin/rooms", ["Report"] = "/admin/report", ["Branding"] = "/admin/branding", ["Messages"] = "/admin/message",
    };

    public HotelInfoPage(IPage page) : base(page)
    {
    }

    private ILocator Location => Page.Locator("#location");
    private ILocator ReportLabel => Page.Locator(".rbc-toolbar-label");

    public async Task<HotelInfoPage> OpenFrontPageAsync()
    {
        await Page.GotoAsync("/");
        await Location.WaitForAsync();
        return this;
    }

    public async Task<IReadOnlyList<string>> LocationHeadingsAsync()
    {
        await Location.ScrollIntoViewIfNeededAsync();
        var headings = Page.Locator("#location h2, #location h3, #location h4, #location h5");
        await headings.First.WaitForAsync();
        return (await headings.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();
    }

    public async Task<string> LocationTextAsync()
    {
        await Location.ScrollIntoViewIfNeededAsync();
        return await Location.InnerTextAsync();
    }

    public async Task<IReadOnlyList<string>> FooterLinksAsync()
    {
        await Page.Locator("footer").ScrollIntoViewIfNeededAsync();
        await Page.Locator("footer a").First.WaitForAsync();
        return (await Page.Locator("footer a").AllInnerTextsAsync()).Select(t => t.Trim()).ToList();
    }

    /// <summary>Opens an admin page by its menu name; the admin must already be logged in.</summary>
    public async Task OpenAdminPageAsync(string name)
    {
        if (!AdminPaths.TryGetValue(name, out var path))
        {
            throw new ArgumentException($"Unknown admin page: {name}");
        }
        await Page.GotoAsync(path);
        await Page.WaitForURLAsync($"**{path}");
    }

    /// <summary>The value of a Branding page field, waiting for the form to be filled from the API.</summary>
    public async Task<string> BrandingValueAsync(string id)
    {
        var field = Page.Locator($"#{id}");
        await Expect(field).Not.ToHaveValueAsync("");
        return (await field.InputValueAsync()).Trim();
    }

    public async Task<IReadOnlyList<string>> RoomTypesAsync()
    {
        await Page.Locator("#type").WaitForAsync();
        return (await Page.Locator("#type option").AllInnerTextsAsync()).Select(t => t.Trim()).ToList();
    }

    public async Task<string> ReportMonthAsync()
    {
        await ReportLabel.WaitForAsync();
        return (await ReportLabel.InnerTextAsync()).Trim();
    }

    public async Task NextReportMonthAsync()
    {
        var before = await ReportMonthAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Next", Exact = true }).ClickAsync();
        await Expect(ReportLabel).Not.ToHaveTextAsync(before);
    }

    /// <summary>Fills and sends the front-page contact form, then waits for the thank-you.</summary>
    public async Task SendContactMessageAsync(string name, string email, string phone, string subject, string message)
    {
        await Page.Locator("#name").ScrollIntoViewIfNeededAsync();
        await Page.Locator("#name").FillAsync(name);
        await Page.Locator("#email").FillAsync(email);
        await Page.Locator("#phone").FillAsync(phone);
        await Page.Locator("#subject").FillAsync(subject);
        await Page.Locator("#description").FillAsync(message);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Submit", Exact = true }).ClickAsync();
        await Expect(Page.GetByText("Thanks for getting in touch")).ToBeVisibleAsync();
    }

    public async Task<IReadOnlyList<string>> InboxRowsAsync()
    {
        var rows = Page.Locator("[id^='message'].detail");
        await rows.First.WaitForAsync();
        return (await rows.AllInnerTextsAsync()).Select(t => System.Text.RegularExpressions.Regex.Replace(t, "\\s+", " ").Trim()).ToList();
    }
}
