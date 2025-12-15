Feature: Advice Slip API testing

  Background:
    Given the Advice API base URL is "https://api.adviceslip.com"

  @random
  Scenario: Retrieve a random advice
    When I request a random advice
    Then the response status should be 200
    And the advice text should not be empty

  @byId
  Scenario: Retrieve an advice by known ID
    Given I know an advice id "2"
    When I request an advice by this id
    Then the response status should be 200
    And the advice text should not be empty

  @search
  Scenario: Search advice by keyword
    When I search advice with keyword "life"
    Then the response status should be 200
    And at least one advice should be returned
