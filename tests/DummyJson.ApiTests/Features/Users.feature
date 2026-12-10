@users
Feature: Users
  As an API consumer
  I want to query and create users
  So that I can find users by their attributes and register new ones

  DummyJSON is stateless: POST /users/add returns the created user but does not save it.

  @challenge @scenario-3
  Scenario: Verify how many users have red hair
    When I filter users where "hair.color" is "Red"
    Then the response status code should be 200
    And every returned user should have "Red" hair
    And the number of returned users should match the reported total
    And there should be 25 users with "Red" hair
    When I retrieve the hair colour of every user
    Then the response status code should be 200
    And the full list should contain every user
    And the filtered count should match the number of users with "Red" hair in the full list

  @challenge @scenario-4
  Scenario: Add a new user with full personal, hair and address details
    Given a new user with the following details:
      | Field      | Value    |
      | FirstName  | Ada      |
      | LastName   | Lovelace |
      | Age        | 36       |
      | Gender     | female   |
      | HairColour | Red      |
      | HairType   | Wavy     |
    And the new user has the following address:
      | Field      | Value           |
      | Address    | 12 Baker Street |
      | City       | London          |
      | State      | Greater London  |
      | StateCode  | GL              |
      | PostalCode | NW1 6XE         |
      | Latitude   | 51.5237         |
      | Longitude  | -0.1585         |
      | Country    | United Kingdom  |
    When I add the new user
    Then the response status code should be 201
    And the response should contain a positive user id
    And the created user's name, age and gender should match the request
    And the created user's hair colour and type should match the request
    And the created user's full address should match the request
