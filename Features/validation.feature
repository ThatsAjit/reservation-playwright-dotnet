@validation
Feature: Form validation
  As the hotel
  I want the contact and reservation forms to explain what is wrong with an entry
  So that guests can correct it and nothing unusable reaches the hotel

  Scenario: A contact phone number that is too short is rejected
    Given I open the hotel site
    When I send a message:
      | name    | Jane Doe                                          |
      | e-mail  | jane.doe@example.com                              |
      | phone   | 0123456                                           |
      | subject | BDD enquiry                                       |
      | message | This enquiry is long enough to pass the length check. |
    Then the contact errors include:
      | Phone must be between 11 and 21 characters. |

  Scenario: A contact phone number that is too long is rejected
    Given I open the hotel site
    When I send a message:
      | name    | Jane Doe                                          |
      | e-mail  | jane.doe@example.com                              |
      | phone   | 0123456789012345678901234                         |
      | subject | BDD enquiry                                       |
      | message | This enquiry is long enough to pass the length check. |
    Then the contact errors include:
      | Phone must be between 11 and 21 characters. |

  Scenario: A contact subject that is too short is rejected
    Given I open the hotel site
    When I send a message:
      | name    | Jane Doe                                          |
      | e-mail  | jane.doe@example.com                              |
      | phone   | 01234567890                                       |
      | subject | Hi                                                |
      | message | This enquiry is long enough to pass the length check. |
    Then the contact errors include:
      | Subject must be between 5 and 100 characters. |

  Scenario: A contact message that is too short is rejected
    Given I open the hotel site
    When I send a message:
      | name    | Jane Doe             |
      | e-mail  | jane.doe@example.com |
      | phone   | 01234567890          |
      | subject | BDD enquiry          |
      | message | Too short            |
    Then the contact errors include:
      | Message must be between 20 and 2000 characters. |

  Scenario: A contact e-mail that is not an address is rejected
    Given I open the hotel site
    When I send a message:
      | name    | Jane Doe                                          |
      | e-mail  | jane.doe.example.com                              |
      | phone   | 01234567890                                       |
      | subject | BDD enquiry                                       |
      | message | This enquiry is long enough to pass the length check. |
    Then the contact errors include:
      | must be a well-formed email address |

  Scenario: A contact message without a name is rejected
    Given I open the hotel site
    When I send a message:
      | e-mail  | jane.doe@example.com                              |
      | phone   | 01234567890                                       |
      | subject | BDD enquiry                                       |
      | message | This enquiry is long enough to pass the length check. |
    Then the contact errors include:
      | Name may not be blank |

  Scenario: A guest first name that is too short is rejected
    Given I open the hotel site
    And I open the booking page of the first room for a stay of 2 nights
    When I click Reserve Now
    And I enter the guest details:
      | first name | Jo                   |
      | last name  | Doe                  |
      | e-mail     | jane.doe@example.com |
      | phone      | 01234567890          |
    And I confirm the reservation
    Then the booking errors include:
      | size must be between 3 and 18 |

  Scenario: A guest last name that is too short is rejected
    Given I open the hotel site
    And I open the booking page of the first room for a stay of 2 nights
    When I click Reserve Now
    And I enter the guest details:
      | first name | Jane                 |
      | last name  | Li                   |
      | e-mail     | jane.doe@example.com |
      | phone      | 01234567890          |
    And I confirm the reservation
    Then the booking errors include:
      | size must be between 3 and 30 |

  Scenario: A guest phone number that is too short is rejected
    Given I open the hotel site
    And I open the booking page of the first room for a stay of 2 nights
    When I click Reserve Now
    And I enter the guest details:
      | first name | Jane                 |
      | last name  | Doe                  |
      | e-mail     | jane.doe@example.com |
      | phone      | 0123456              |
    And I confirm the reservation
    Then the booking errors include:
      | size must be between 11 and 21 |

  Scenario: A guest e-mail that is not an address is rejected
    Given I open the hotel site
    And I open the booking page of the first room for a stay of 2 nights
    When I click Reserve Now
    And I enter the guest details:
      | first name | Jane                 |
      | last name  | Doe                  |
      | e-mail     | jane.doe.example.com |
      | phone      | 01234567890          |
    And I confirm the reservation
    Then the booking errors include:
      | must be a well-formed email address |

  Scenario: A reservation without an e-mail and phone number is rejected
    Given I open the hotel site
    And I open the booking page of the first room for a stay of 2 nights
    When I click Reserve Now
    And I enter the guest details:
      | first name | Jane |
      | last name  | Doe  |
    And I confirm the reservation
    Then the booking errors include:
      | must not be empty |
