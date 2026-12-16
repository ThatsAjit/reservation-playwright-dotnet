using HotelTests.Pages;
using HotelTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace HotelTests.Steps;

/// <summary>The front page: branding, navigation bar, room card details and the availability search.</summary>
[Binding]
public sealed class FrontPageSteps
{
    private readonly ScenarioState _state;

    public FrontPageSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I click Check Availability")]
    public Task WhenIClickCheckAvailability() => _state.RequireHome().CheckAvailabilityAsync();

    [When("I follow the {string} navigation link")]
    public Task WhenIFollowTheNavigationLink(string text) => _state.RequireHome().FollowNavLinkAsync(text);

    [Then("the page heading welcomes me to {string}")]
    public async Task ThenThePageHeadingWelcomesMeTo(string hotel)
    {
        Assert.That(await _state.RequireHome().HeroHeadingAsync(), Is.EqualTo("Welcome to " + hotel), "Hero heading");
    }

    [Then("the navigation brand shows {string}")]
    public async Task ThenTheNavigationBrandShows(string hotel)
    {
        Assert.That(await _state.RequireHome().BrandNameAsync(), Is.EqualTo(hotel), "Navigation brand");
    }

    [Then("the navigation bar offers:")]
    public async Task ThenTheNavigationBarOffers(DataTable table)
    {
        var links = await _state.RequireHome().NavLinksAsync();
        foreach (var link in ScenarioState.Column(table))
        {
            Assert.That(links, Does.Contain(link));
        }
    }

    [Then("every room card shows a room type, a description and at least {int} feature(s)")]
    public async Task ThenEveryRoomCardShowsTypeDescriptionAndFeatures(int minFeatures)
    {
        var home = _state.RequireHome();
        foreach (var card in await home.RoomCards.AllAsync())
        {
            var type = await home.CardTypeAsync(card);
            Assert.That(type, Is.Not.Empty, "Room type on card");
            Assert.That(await home.CardDescriptionAsync(card), Is.Not.Empty, "Description on card " + type);
            Assert.That(await home.CardFeatureCountAsync(card), Is.GreaterThanOrEqualTo(minFeatures), "Features on card " + type);
        }
    }

    [Then("every room card prices the room in pounds per night")]
    public async Task ThenEveryRoomCardPricesTheRoomInPoundsPerNight()
    {
        var home = _state.RequireHome();
        foreach (var card in await home.RoomCards.AllAsync())
        {
            var price = await home.CardPriceAsync(card);
            Assert.That(price, Does.Match(@"^£\d+ per night$"), "Price on card " + await home.CardTypeAsync(card));
        }
    }

    [Then("every Book now link has check-in today and check-out tomorrow")]
    public async Task ThenEveryBookNowLinkHasCheckInTodayAndCheckOutTomorrow()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var expected = $"?checkin={today:yyyy-MM-dd}&checkout={today.AddDays(1):yyyy-MM-dd}";
        foreach (var href in await _state.RequireHome().BookNowLinksAsync())
        {
            Assert.That(href, Does.EndWith(expected));
        }
    }

    [Then("I am on the admin login")]
    public async Task ThenIAmOnTheAdminLogin()
    {
        _state.Admin = await new AdminPage(_state.Page).WaitForLoginAsync();
        Assert.That(await _state.Admin.IsLoginDisplayedAsync(), Is.True, "Admin login form is shown");
    }
}
