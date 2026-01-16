Feature: Ticket validity
  In order to keep the entrance queue moving
  As a venue host
  I want to confirm whether tickets presented at the door are valid

  Background:
    Given the ticketing system knows about the "SpecFlow Vibes Live" event

  Scenario Outline: Checking the ticket validity window
    Given I purchased a ticket on <purchaseDate>
    And the ticket is valid for <validityDays> days
    When I attempt to enter on <entryDate>
    Then the ticket should be <status>
    And I should see the message "<message>"

    Examples:
      | purchaseDate | validityDays | entryDate   | status  | message                                           |
      | 2024-05-01   | 7            | 2024-05-05  | valid   | Ticket is valid for entry to SpecFlow Vibes Live. |
      | 2024-05-01   | 7            | 2024-05-11  | invalid | Ticket expired on 2024-05-08.                     |
      | 2024-05-01   | 7            | 2024-04-30  | invalid | Ticket cannot be used before purchase.            |

  Scenario: Detecting a cancelled ticket
    Given I purchased a ticket on 2024-05-01
    And the ticket is valid for 30 days
    And the ticket has been cancelled
    When I attempt to enter on 2024-05-10
    Then the ticket should be invalid
    And I should see the message "Ticket was cancelled."
