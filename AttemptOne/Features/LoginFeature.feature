Feature: LoginFeature

A short summary of the feature

@smoke
Scenario: Login with Invalid Credentials
	#Given User is at login page
	#When User enter incorrect username and password
	#Then Error message should appear


@regression
Scenario: Login with Valid Credentials
	#Given User is at login page
	#When User enter Correct username and password
	#Then User is succesfully logged in

Scenario: Verify login via API
    Given I verify login via API
