@ui
Feature: Todo management
  As a user of the TodoMVC app
  I want to manage my todo items
  So that I can keep track of my tasks

  Background:
    Given I open the todo app

  Scenario: Adding a todo item
    When I add a todo "Buy milk"
    Then "Buy milk" should be visible in the list

  Scenario: Completing a todo item
    When I add a todo "Walk the dog"
    And I mark "Walk the dog" as completed
    Then "Walk the dog" should be marked as completed

  Scenario: Filtering active todos hides completed ones
    When I add a todo "Task 1"
    And I add a todo "Task 2"
    And I mark "Task 1" as completed
    And I filter by "Active"
    Then "Task 1" should not be visible in the list
    And "Task 2" should be visible in the list
