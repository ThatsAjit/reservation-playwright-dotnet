using System.Globalization;
using HotelTests.Pages;
using HotelTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace HotelTests.Steps;

/// <summary>Location section, footer, branding consistency, room types, report calendar and the contact-to-inbox round trip.</summary>
[Binding]
public sealed class HotelInfoSteps
{
    private const string Guest = "Portfolio Guest";
    private readonly ScenarioState _state;
    private string? _subject;

    public HotelInfoSteps(ScenarioState state)
    {
        _state = state;
    }

    private HotelInfoPage Info => new(_state.Page);

    private static string Month(DateTime date) => date.ToString("MMMM yyyy", CultureInfo.InvariantCulture);

    [When("I open the {string} admin page")]
    public Task WhenIOpenTheAdminPage(string name) => Info.OpenAdminPageAsync(name);

    [When("I move the report calendar to the next month")]
    public Task WhenIMoveTheReportCalendarToTheNextMonth() => Info.NextReportMonthAsync();

    [When("I send a contact message with a unique subject")]
    public Task WhenISendAContactMessageWithAUniqueSubject()
    {
        _subject = $"Portfolio check {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        return Info.SendContactMessageAsync(Guest, "guest@example.com", "01234567890", _subject,
            "Is the Suite available for a quiet weekend in spring?");
    }

    [Then("the location section has the headings:")]
    public async Task ThenTheLocationSectionHasTheHeadings(DataTable table) =>
        Assert.That(await Info.LocationHeadingsAsync(), Is.EqualTo(ScenarioState.Column(table)), "Location headings");

    [Then("the footer links include:")]
    public async Task ThenTheFooterLinksInclude(DataTable table) =>
        Assert.That(await Info.FooterLinksAsync(), Is.SupersetOf(ScenarioState.Column(table)), "Footer links");

    [Then("the front page location section shows the branding phone, email and post code")]
    public async Task ThenTheFrontPageLocationSectionShowsTheBrandingPhoneEmailAndPostCode()
    {
        var info = Info;
        var values = new[] { await info.BrandingValueAsync("contactPhone"), await info.BrandingValueAsync("contactEmail"), await info.BrandingValueAsync("postCode") };
        var location = await (await info.OpenFrontPageAsync()).LocationTextAsync();
        foreach (var value in values)
        {
            Assert.That(location, Does.Contain(value), "Branding value on the front page");
        }
    }

    [Then("the room type dropdown offers:")]
    public async Task ThenTheRoomTypeDropdownOffers(DataTable table) =>
        Assert.That(await Info.RoomTypesAsync(), Is.EqualTo(ScenarioState.Column(table)), "Room types");

    [Then("the report calendar shows the current month")]
    public async Task ThenTheReportCalendarShowsTheCurrentMonth() =>
        Assert.That(await Info.ReportMonthAsync(), Is.EqualTo(Month(DateTime.Now)), "Report month");

    [Then("the report calendar shows next month")]
    public async Task ThenTheReportCalendarShowsNextMonth() =>
        Assert.That(await Info.ReportMonthAsync(), Is.EqualTo(Month(DateTime.Now.AddMonths(1))), "Report month");

    [Then("the inbox lists my message with my name and subject")]
    public async Task ThenTheInboxListsMyMessageWithMyNameAndSubject()
    {
        var rows = await Info.InboxRowsAsync();
        Assert.That(rows.Any(r => r.Contains(Guest) && r.Contains(_subject!)), Is.True, $"No inbox row for {Guest} / {_subject} in {string.Join(" | ", rows)}");
    }
}
