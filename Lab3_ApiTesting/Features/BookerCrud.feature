Feature: Booking CRUD operations
  Testing create, read, update and delete operations of the Restful Booker API.

  Background:
    Given the base URL is "https://restful-booker.herokuapp.com"
    And I have booking data

  @create
  Scenario: Create a new booking
    When I send a request to create a booking
    Then the status code should be 200
    And the response should contain a booking id
    And the created booking's firstname should be "Vika"

  @read
  Scenario: Read an existing booking
    Given a booking has already been created
    When I send a request to read the booking
    Then the status code should be 200
    And the retrieved booking's firstname should be "Vika"

  @update
  Scenario: Update an existing booking
    Given a booking has already been created
    And I am authenticated
    And I have updated booking data
    When I send a request to update the booking
    Then the status code should be 200
    And the updated booking's firstname should be "Viktoriia"

  @delete
  Scenario: Delete an existing booking
    Given a booking has already been created
    And I am authenticated
    When I send a request to delete the booking
    Then the status code should be 201
    And the booking should no longer exist
