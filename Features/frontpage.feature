@frontpage
Feature: Front page
  As a guest
  I want the front page to present the hotel, its rooms and the way around the site
  So that I can find what I need before booking

  Background:
    Given I open the hotel site

  Scenario: The page is branded with the hotel name
    Then the page heading welcomes me to "Shady Meadows B&B"
    And the navigation brand shows "Shady Meadows B&B"

  Scenario: The navigation bar links to every section and the admin area
    Then the navigation bar offers:
      | Rooms     |
      | Booking   |
      | Amenities |
      | Location  |
      | Contact   |
      | Admin     |

  Scenario: Every room card shows its type, description, features and a nightly price in pounds
    Then every room card shows a room type, a description and at least 1 feature
    And every room card prices the room in pounds per night

  Scenario: The default availability search is a one-night stay from today
    Then every Book now link has check-in today and check-out tomorrow

  Scenario: Checking availability for the default dates keeps every room bookable
    When I click Check Availability
    Then at least 1 room is listed
    And every Book now link has check-in today and check-out tomorrow

  Scenario: The Admin link opens the admin login
    When I follow the "Admin" navigation link
    Then I am on the admin login
