@products
Feature: Products
  As an API consumer
  I want to search, page through and update products
  So that I can find and maintain product information

  @challenge @scenario-5
  Scenario: Verify the price of the iPhone 13 Pro
    When I search for products matching "iPhone 13 Pro"
    Then the response status code should be 200
    And the search results should include exactly one product titled "iPhone 13 Pro"
    And the price of the product titled "iPhone 13 Pro" should be 1099.99

  @challenge @scenario-6
  Scenario: Retrieve the 15th product using pagination
    When I request product number 15 from the product list using pagination
    Then the response status code should be 200
    And the page should contain exactly 1 product
    And the page should start at skip 14 with a limit of 1
    And the product on the page should have the following details:
      | Id | Title                            | Price  |
      | 15 | Wooden Bathroom Sink With Mirror | 799.99 |

  @challenge @scenario-7
  Scenario: Update the title of product 121
    Given I have retrieved product 121
    When I update the title of the stored product to "iPhone 5s (Refurbished)"
    Then the response status code should be 200
    And the response should contain the updated title for the stored product
