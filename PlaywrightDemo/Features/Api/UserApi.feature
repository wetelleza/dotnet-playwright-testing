@api
Feature: User API
  As a QA engineer
  I want to verify the Users API behavior
  So that I can catch regressions early

  Background:
    Given the ReqRes API client

  Scenario: Fetching an existing user returns 200
    When I request the user with id 2
    Then the response status code should be 200
    And the response user id should be 2

  Scenario: Creating a user returns 201
    When I create a user from test data "newUser"
    Then the response status code should be 201
    And the response name should be "morpheus"
