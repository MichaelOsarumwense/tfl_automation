@auth
Feature: Authentication
  As an API consumer
  I want to authenticate with DummyJSON
  So that I can make requests on behalf of a known user

  Tokens and identity details returned at login are stored for the scenario
  and reused by later requests and assertions.

  @challenge @scenario-1
  Scenario: Authenticate a user and store the access token
    When I log in with valid credentials
    Then the response status code should be 200
    And the stored access token should identify the logged-in user

  @challenge @scenario-2
  Scenario: Validate the id, first name and last name of the authenticated user
    Given I am logged in with valid credentials
    When I request the current user with the stored access token
    Then the response status code should be 200
    And the current user's id, first name and last name should match the login response
    And the current user should be:
      | Field     | Value   |
      | Id        | 1       |
      | FirstName | Emily   |
      | LastName  | Johnson |
