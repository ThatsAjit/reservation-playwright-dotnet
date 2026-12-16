using HotelTests.Support;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace HotelTests.Pages;

/// <summary>Admin login (/admin) and the rooms administration (/admin/rooms) with the create-room form.</summary>
public class AdminPage : BasePage
{
    public AdminPage(IPage page) : base(page)
    {
    }

    private ILocator Username => Page.Locator("#username");
    private ILocator Password => Page.Locator("#password");
    public ILocator LoginButton => Page.Locator("#doLogin");
    public ILocator RoomRows => Page.Locator("[data-testid='roomlisting']");
    private ILocator NavLinks => Page.Locator("nav a, .navbar a");
    private ILocator LogoutButton => Page.GetByRole(AriaRole.Button, new() { Name = "Logout", Exact = true });
    private ILocator RoomName => Page.Locator("#roomName");
    private ILocator RoomType => Page.Locator("#type");
    private ILocator RoomAccessible => Page.Locator("#accessible");
    private ILocator RoomPrice => Page.Locator("#roomPrice");
    private ILocator CreateButton => Page.Locator("#createRoom");

    public async Task<AdminPage> OpenLoginAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/admin");
        await LoginButton.WaitForAsync();
        return this;
    }

    /// <summary>Waits for the login form after arriving at /admin through a link rather than OpenLoginAsync().</summary>
    public async Task<AdminPage> WaitForLoginAsync()
    {
        await LoginButton.WaitForAsync();
        return this;
    }

    public Task<bool> IsLoginDisplayedAsync() => LoginButton.IsVisibleAsync();

    /// <summary>Submits the login form; the caller decides whether to expect the rooms page or the login page.</summary>
    public async Task<AdminPage> LoginAsync(string username, string password)
    {
        await Username.FillAsync(username);
        await Password.FillAsync(password);
        await LoginButton.ClickAsync();
        return this;
    }

    public async Task<AdminPage> LoginExpectingRoomsAsync(string username, string password)
    {
        await LoginAsync(username, password);
        return await WaitForRoomsAsync();
    }

    public async Task<AdminPage> WaitForRoomsAsync()
    {
        await Page.WaitForURLAsync("**/admin/rooms**");
        await RoomName.WaitForAsync();
        await RoomRows.First.WaitForAsync(); // the room list loads asynchronously
        return this;
    }

    public async Task<bool> IsOnRoomsAsync() => Page.Url.Contains("/admin/rooms") && await RoomName.IsVisibleAsync();

    public Task<int> RoomCountAsync() => RoomRows.CountAsync();

    /// <summary>Each administered room as its row text, e.g. "101 Single true 100 TV, WiFi, Safe".</summary>
    public async Task<IReadOnlyList<string>> RoomRowsAsync() =>
        (await RoomRows.AllInnerTextsAsync()).Select(t => System.Text.RegularExpressions.Regex.Replace(t, @"\s+", " ").Trim()).ToList();

    public async Task<IReadOnlyList<string>> NavLinksAsync() =>
        (await NavLinks.AllInnerTextsAsync()).Select(t => t.Trim()).Where(t => t.Length > 0).ToList();

    /// <summary>Fills the create-room form and submits it; the new row appears when the API call completes.</summary>
    public async Task<AdminPage> CreateRoomAsync(string number, string type, bool accessible, int price, IEnumerable<string> features)
    {
        await RoomName.FillAsync(number);
        await RoomType.SelectOptionAsync(new SelectOptionValue { Label = type });
        await RoomAccessible.SelectOptionAsync(new SelectOptionValue { Label = accessible.ToString().ToLowerInvariant() });
        await RoomPrice.FillAsync(price.ToString());
        foreach (var feature in features)
        {
            await Page.Locator($"#{feature.ToLowerInvariant()}Checkbox").CheckAsync();
        }
        var before = await RoomCountAsync();
        await CreateButton.ClickAsync();
        await Expect(RoomRows).ToHaveCountAsync(before + 1);
        return this;
    }

    /// <summary>Logout sends the administrator to the public front page (room cards), not back to the login form.</summary>
    public async Task<HomePage> LogoutAsync()
    {
        await LogoutButton.ClickAsync();
        var home = new HomePage(Page);
        await home.RoomCards.First.WaitForAsync();
        return home;
    }
}
