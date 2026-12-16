using HotelTests.Support;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace HotelTests.Pages;

/// <summary>Shady Meadows B&amp;B front page: room cards, availability check and the contact form.</summary>
public class HomePage : BasePage
{
    public HomePage(IPage page) : base(page)
    {
    }

    public ILocator RoomCards => Page.Locator(".room-card");
    private ILocator HeroHeading => Page.Locator("h1").First;
    private ILocator NavBrand => Page.Locator("a.navbar-brand");
    private ILocator NavLinks => Page.Locator("nav a.nav-link");
    private ILocator CheckAvailabilityButton => Page.GetByRole(AriaRole.Button, new() { Name = "Check Availability", Exact = true });
    private ILocator ContactName => Page.Locator("#name");
    private ILocator ContactEmail => Page.Locator("#email");
    private ILocator ContactPhone => Page.Locator("#phone");
    private ILocator ContactSubject => Page.Locator("#subject");
    private ILocator ContactMessage => Page.Locator("#description");
    private ILocator ContactSubmit => Page.GetByRole(AriaRole.Button, new() { Name = "Submit", Exact = true });
    public ILocator ContactErrors => Page.Locator(".alert-danger");

    public async Task<HomePage> OpenAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/");
        await RoomCards.First.WaitForAsync();
        return this;
    }

    public Task<int> RoomCountAsync() => RoomCards.CountAsync();

    /// <summary>Card texts, each expected to mention a "per night" price.</summary>
    public async Task<IReadOnlyList<string>> RoomCardTextsAsync() =>
        (await RoomCards.AllInnerTextsAsync()).Select(t => t.Replace('\n', ' ')).ToList();

    public async Task<IReadOnlyList<string>> BookNowLinksAsync()
    {
        var links = new List<string>();
        foreach (var card in await RoomCards.AllAsync())
        {
            links.Add(await card.Locator("a", new() { HasText = "Book now" }).GetAttributeAsync("href") ?? "");
        }
        return links;
    }

    /// <summary>The room id from the first card's Book now link, e.g. 3 from /reservation/3?checkin=...</summary>
    public async Task<string> FirstRoomIdAsync()
    {
        var href = (await BookNowLinksAsync())[0];
        return System.Text.RegularExpressions.Regex.Match(href, @"/reservation/(\d+)").Groups[1].Value;
    }

    public async Task<BookingPage> OpenBookingAsync(string roomId, string checkin, string checkout)
    {
        await Page.GotoAsync($"{TestConfig.BaseUrl.TrimEnd('/')}/reservation/{roomId}?checkin={checkin}&checkout={checkout}");
        return await new BookingPage(Page).WaitForLoadAsync();
    }

    /// <summary>Keys: name, e-mail, phone, subject, message. Only the keys present are filled.</summary>
    public async Task<HomePage> FillContactFormAsync(IReadOnlyDictionary<string, string> form)
    {
        if (form.TryGetValue("name", out var name)) await ContactName.FillAsync(name);
        if (form.TryGetValue("e-mail", out var email)) await ContactEmail.FillAsync(email);
        if (form.TryGetValue("phone", out var phone)) await ContactPhone.FillAsync(phone);
        if (form.TryGetValue("subject", out var subject)) await ContactSubject.FillAsync(subject);
        if (form.TryGetValue("message", out var message)) await ContactMessage.FillAsync(message);
        return this;
    }

    public async Task<HomePage> SubmitContactFormAsync()
    {
        await ContactSubmit.ClickAsync();
        return this;
    }

    /// <summary>Lines of the red validation box under the contact form.</summary>
    public async Task<IReadOnlyList<string>> ContactErrorsAsync()
    {
        await ContactErrors.First.WaitForAsync();
        return (await ContactErrors.First.InnerTextAsync()).Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
    }

    public Task WaitForTextAsync(string text) =>
        Expect(Page.Locator("body")).ToContainTextAsync(text);

    /// <summary>The hero heading, "Welcome to &lt;hotel name&gt;".</summary>
    public async Task<string> HeroHeadingAsync() => (await HeroHeading.InnerTextAsync()).Trim();

    /// <summary>The hotel name in the navigation bar brand link.</summary>
    public async Task<string> BrandNameAsync() => (await NavBrand.TextContentAsync() ?? "").Trim();

    /// <summary>Navigation bar link texts; read as text content so a collapsed menu still reports them.</summary>
    public async Task<IReadOnlyList<string>> NavLinksAsync() =>
        (await NavLinks.AllTextContentsAsync()).Select(t => t.Trim()).Where(t => t.Length > 0).ToList();

    /// <summary>Clicks a navigation bar link by its text; forced because the menu may be collapsed.</summary>
    public Task FollowNavLinkAsync(string text) =>
        NavLinks.Filter(new() { HasTextString = text }).First.ClickAsync(new() { Force = true });

    public async Task<string> CardTypeAsync(ILocator card) => (await card.Locator(".card-title").InnerTextAsync()).Trim();

    public async Task<string> CardDescriptionAsync(ILocator card) => (await card.Locator("p.card-text").InnerTextAsync()).Trim();

    public Task<int> CardFeatureCountAsync(ILocator card) => card.Locator(".badge").CountAsync();

    /// <summary>The footer price text, e.g. "£100 per night".</summary>
    public async Task<string> CardPriceAsync(ILocator card) =>
        System.Text.RegularExpressions.Regex.Replace(await card.Locator(".card-footer .fw-bold").InnerTextAsync(), @"\s+", " ").Trim();

    /// <summary>Re-queries the rooms for the dates in the availability form and waits for the list to render again.</summary>
    public async Task<HomePage> CheckAvailabilityAsync()
    {
        await CheckAvailabilityButton.ClickAsync();
        await RoomCards.First.WaitForAsync();
        return this;
    }
}
