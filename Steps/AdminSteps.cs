using HotelTests.Pages;
using HotelTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace HotelTests.Steps;

[Binding]
public sealed class AdminSteps
{
    private readonly ScenarioState _state;

    public AdminSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I open the admin login")]
    [When("I open the admin login")]
    public async Task GivenIOpenTheAdminLogin()
    {
        _state.Admin = await new AdminPage(_state.Page).OpenLoginAsync();
    }

    [Given("I log in as the demo admin")]
    [When("I log in as the demo admin")]
    public Task WhenILogInAsTheDemoAdmin() => _state.RequireAdmin().LoginExpectingRoomsAsync(TestConfig.DemoUsername, TestConfig.DemoPassword);

    [When("I log in as {string} with password {string}")]
    public Task WhenILogInAsWithPassword(string username, string password) => _state.RequireAdmin().LoginAsync(username, password);

    [When("I create a room with a unique number, type {string}, price {int} and the {string} feature")]
    public async Task WhenICreateARoom(string type, int price, string feature)
    {
        var number = (1000 + DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 9000).ToString();
        await _state.RequireAdmin().CreateRoomAsync(number, type, true, price, new[] { feature });
        _state.NewRoomNumber = number;
    }

    [When("I log out")]
    public async Task WhenILogOut()
    {
        _state.Home = await _state.RequireAdmin().LogoutAsync();
    }

    [Then("I am on the hotel front page")]
    public async Task ThenIAmOnTheHotelFrontPage()
    {
        Assert.That(await _state.RequireHome().RoomCountAsync(), Is.GreaterThan(0), "Room cards shown on the front page");
    }

    [Then("I am on the rooms administration")]
    public async Task ThenIAmOnTheRoomsAdministration()
    {
        Assert.That(await _state.RequireAdmin().IsOnRoomsAsync(), Is.True, _state.Page.Url);
    }

    [Then("at least {int} room is administered")]
    public async Task ThenAtLeastRoomIsAdministered(int min)
    {
        Assert.That(await _state.RequireAdmin().RoomCountAsync(), Is.GreaterThanOrEqualTo(min), "Rooms");
    }

    [Then("the admin menu includes:")]
    public async Task ThenTheAdminMenuIncludes(DataTable table)
    {
        var links = await _state.RequireAdmin().NavLinksAsync();
        foreach (var link in ScenarioState.Column(table))
        {
            Assert.That(links, Does.Contain(link));
        }
    }

    [Then("I am still on the admin login")]
    public async Task ThenIAmStillOnTheAdminLogin()
    {
        Assert.That(await _state.RequireAdmin().IsLoginDisplayedAsync(), Is.True, "Login form shown");
        Assert.That(_state.Page.Url, Does.EndWith("/admin"));
    }

    [Then("the room list includes the new room with type {string} and price {int}")]
    public async Task ThenTheRoomListIncludesTheNewRoom(string type, int price)
    {
        var expected = $"{_state.RequireNewRoomNumber()} {type} true {price}";
        var rows = await _state.RequireAdmin().RoomRowsAsync();
        Assert.That(rows.Any(r => r.StartsWith(expected)), Is.True, $"{expected} in [{string.Join(" | ", rows)}]");
    }
}
