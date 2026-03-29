Feature: LoginLogout

As a user of the system
I would want to login and logout
So that I can verify authentication works

Scenario: Login and Logout
	Given Login to the application
	When Open menu and click on Logout
	Then Validate user is logged out
