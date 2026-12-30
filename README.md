# Hotel Reservation UI Automation (Playwright + C#, Reqnroll BDD)

Playwright / Reqnroll / NUnit framework on .NET 8 for the public Restful Booker Platform demo, the
"Shady Meadows B&B" hotel booking site:
[automationintesting.online](https://automationintesting.online/). Covers the room listing, the
room booking page (calendar, price summary, guest details, confirmation, validation), the contact
form and the admin area (login, room list, creating a room, logout).

The admin account (admin / password) is the platform's published demo login and is kept in
`appsettings.json` (`DemoUsername`, `DemoPassword`, overridable by `DEMO_USERNAME` /
`DEMO_PASSWORD`). It is not a secret.

Scenarios are written in Gherkin under `Features/`. Step definitions drive Page Objects, and a
per-scenario `ScenarioState` (Reqnroll context injection) carries state, including the stay dates
chosen for the booking. Reqnroll is the open-source successor of SpecFlow with the same bindings and
project model. One browser is launched per test run and every scenario gets its own context.

A matching Selenium + Java (Cucumber BDD) framework lives in the separate `reservation-selenium-java` repository.

Notes:

- The demo is shared and resets regularly; other people create rooms and bookings at the same time.
  Scenarios therefore book the first listed room for a stay 120 to 270 days ahead (the offset moves
  with the clock), create rooms with a unique number, and never assume particular room names.
- Admin Logout sends the administrator to the public front page, not back to the login form.

## Features and scenarios (35)

| Feature (tag) | Scenario |
|---|---|
| rooms (`@rooms`) | The home page lists rooms with a nightly price and a booking link |
| rooms | The Book now link carries check-in and check-out dates |
| booking (`@booking`) | The booking page shows the room, the calendar and the price summary |
| booking | Reserving with guest details confirms the booking for the chosen dates |
| booking | Reserving without guest details shows validation errors |
| booking | Cancelling the reservation form returns to the calendar |
| contact (`@contact`) | Submitting the contact form thanks the sender |
| contact | Submitting an empty contact form shows validation errors |
| admin (`@admin`) | Admin login opens the rooms administration |
| admin | Admin login with a wrong password stays on the login page |
| admin | Creating a room adds it to the list |
| admin | Logging out returns to the front page |
| frontpage (`@frontpage`) | The page is branded with the hotel name |
| frontpage | The navigation bar links to every section and the admin area |
| frontpage | Every room card shows its type, description, features and a nightly price in pounds |
| frontpage | The default availability search is a one-night stay from today |
| frontpage | Checking availability for the default dates keeps every room bookable |
| frontpage | The Admin link opens the admin login |
| hotel-info (`@hotelinfo`) | The location section lists the hotel's contact details and directions |
| hotel-info | The footer links to every section and the admin panel |
| hotel-info | The front page shows the contact details set on the branding page |
| hotel-info | The room form offers five room types |
| hotel-info | The report calendar opens on the current month and moves a month at a time |
| hotel-info | A message sent from the front page reaches the admin inbox |
| validation (`@validation`) | A contact phone number that is too short is rejected |
| validation | A contact phone number that is too long is rejected |
| validation | A contact subject that is too short is rejected |
| validation | A contact message that is too short is rejected |
| validation | A contact e-mail that is not an address is rejected |
| validation | A contact message without a name is rejected |
| validation | A guest first name that is too short is rejected |
| validation | A guest last name that is too short is rejected |
| validation | A guest phone number that is too short is rejected |
| validation | A guest e-mail that is not an address is rejected |
| validation | A reservation without an e-mail and phone number is rejected |

## Running

Requirements: .NET 8 SDK (or newer) and PowerShell 7 for the browser install.

```powershell
dotnet build
```

```powershell
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

```powershell
dotnet test
```

Run one feature by tag (Reqnroll maps tags to NUnit categories):

```powershell
dotnet test --filter "TestCategory=booking"
```

| Setting | Env var | Default (appsettings.json) |
|---|---|---|
| Browser | `BROWSER` | `chromium` (`firefox`, `webkit`, or a channel such as `chrome`, `msedge`) |
| Headless | `HEADLESS` | `true` |
| Base URL | `BASE_URL` | `https://automationintesting.online` |
| Admin account | `DEMO_USERNAME` / `DEMO_PASSWORD` | the published admin login |
| Traces | `PW_TRACE` | `retain-on-failure` (`on`, `off`) |

Artifacts land next to the test assembly: `bin/Debug/net8.0/test-artifacts/traces/*.zip`
(open with `pwsh bin/Debug/net8.0/playwright.ps1 show-trace <file>`) and
`bin/Debug/net8.0/test-artifacts/screenshots/`.

## Continuous integration

`.github/workflows/ui-tests.yml` builds, installs Chromium and runs the scenarios headless for every push and pull request to `main`, then uploads results and traces.

## Layout

```
HotelTests.csproj
appsettings.json
reqnroll.json
GlobalUsings.cs
Features/                  rooms, booking, contact, admin, frontpage
Steps/                     GuestSteps, AdminSteps, FrontPageSteps
Support/Hooks.cs           browser per run, context per scenario, trace + screenshot on failure
Support/ScenarioState.cs   state shared between steps (pages, stay dates, new room), table helpers
Support/TestConfig.cs      settings with env overrides
Pages/                     BasePage, HomePage, BookingPage, AdminPage
```
