@carts
Feature: Carts
  A shopper can add products to a cart or find and delete an existing cart.
  Each write is simulated by DummyJSON.

  Background:
    Given I am logged in with valid credentials

  @challenge @scenario-8
  Scenario: Add 5 products to a cart and check the sum of their discount percentages
    Given I have retrieved the following products from the catalogue:
      | ProductId | Quantity |
      | 1         | 1        |
      | 15        | 2        |
      | 50        | 1        |
      | 123       | 1        |
      | 144       | 3        |
    When I add the retrieved products to a new cart for the logged-in user
    Then the response status code should be 201
    And the cart should belong to the logged-in user
    And the cart should contain 5 products with a total quantity of 8
    And each cart product's discount percentage should match the catalogue
    And the sum of the five line discount percentages should be 48.53
    And the cart's price totals should be consistent with its products

  @challenge @scenario-9
  Scenario: Delete a cart
    Given I have found an existing cart for the logged-in user
    When I delete the selected cart
    Then the response status code should be 200
    And the response should confirm the selected cart was deleted
