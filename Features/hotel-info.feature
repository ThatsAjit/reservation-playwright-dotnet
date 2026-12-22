@hotelinfo
Feature: Hotel information and admin tools
  As a guest or the hotel's administrator
  I want the hotel's details to be easy to find and the admin tools to work
  So that guests can reach the hotel and the admin can run it

  Scenario: The location section lists the hotel's contact details and directions
    Given I open the hotel site
    Then the location section has the headings:
      | Our Location        |
      | Contact Information |
      | Address             |
      | Phone               |
      | Email               |
      | Getting Here        |

  Scenario: The footer links to every section and the admin panel
    Given I open the hotel site
    Then the footer links include:
      | Home        |
      | Rooms       |
      | Booking     |
      | Contact     |
      | Admin panel |

  Scenario: The front page shows the contact details set on the branding page
    Given I open the admin login
    And I log in as the demo admin
    When I open the "Branding" admin page
    Then the front page location section shows the branding phone, email and post code

  Scenario: The room form offers five room types
    Given I open the admin login
    When I log in as the demo admin
    Then the room type dropdown offers:
      | Single |
      | Twin   |
      | Double |
      | Family |
      | Suite  |

  Scenario: The report calendar opens on the current month and moves a month at a time
    Given I open the admin login
    And I log in as the demo admin
    When I open the "Report" admin page
    Then the report calendar shows the current month
    When I move the report calendar to the next month
    Then the report calendar shows next month

  Scenario: A message sent from the front page reaches the admin inbox
    Given I open the hotel site
    When I send a contact message with a unique subject
    And I open the admin login
    And I log in as the demo admin
    And I open the "Messages" admin page
    Then the inbox lists my message with my name and subject
