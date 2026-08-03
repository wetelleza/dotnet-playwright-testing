@ui
Feature: SauceDemo checkout
  As a shopper
  I want to buy a product
  So that I can complete my purchase

  Background:
    Given I am logged into SauceDemo as "standard_user"

  Scenario: Completing a purchase for a single product
    When I add "Sauce Labs Backpack" to the cart
    And I go to the cart
    Then the cart should contain "Sauce Labs Backpack"
    When I proceed to checkout
    And I fill in checkout information "John" "Doe" "10001"
    And I finish the checkout
    Then I should see the order confirmation "Thank you for your order!"
