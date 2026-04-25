Feature: Get User API

  As a system
  I want to retrieve user details
  So that I can validate API responses

  Scenario: Retrieve a single user successfully
    Given the API is available
    When I send a GET request to retrieve a single user
    Then the response status code should be 200
    And the user data should be returned

  Scenario: Create a new user successfully
    Given the API is available
    When I send a POST request to create a user
    Then the response status code should be 201
    And the created user should be returned

  Scenario: Retrieve a non-existent user
    Given the API is available
    When I send a GET request to retrieve a non-existent user
    Then the response status code should be 404