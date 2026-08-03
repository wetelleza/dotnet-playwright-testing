@ui
Feature: SauceDemo login
  As a shopper
  I want to log into the SauceDemo store
  So that I can browse and buy products

  Background:
    Given I open the SauceDemo login page

  Scenario Outline: Rejected login attempts
    When I log in as "<username>" with password "<password>"
    Then I should see the login error "<error>"

    Examples:
      | username            | password       | error                                                            |
      | locked_out_user     | secret_sauce   | Epic sadface: Sorry, this user has been locked out.              |
      | standard_user       | wrong_password | Epic sadface: Username and password do not match any user in this service |

  Scenario: Successful login
    When I log in as "standard_user" with password "secret_sauce"
    Then I should see the inventory page
