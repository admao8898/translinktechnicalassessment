# TransLink QA Technical Assessment

# 

# Overview

# 

# This project demonstrates automated UI testing of the TransLink website using Selenium WebDriver, C# and NUnit.

# 

# The automated test validates the process of searching for a bus schedule, applying date and time filters, selecting a bus stop, and adding the selected stop to favourites.

# 

# Technologies

# 

# C#

# 

# .NET 9

# 

# Selenium WebDriver

# 

# NUnit

# 

# Google Chrome

# 

# Page Object Model (POM)

# 

# Prerequisites

# 

# .NET 9 SDK

# 

# Google Chrome

# 

# Visual Studio with .NET 9 support (optional)

# 

# Test Execution

# 

# Clone the repository.

# 

# Open TranslinkTechnicalAssessment.sln in Visual Studio.

# 

# Restore the NuGet packages.

# 

# Build the solution.

# 

# Open Test Explorer and run the automated test.

# 

# Alternatively, execute the following commands from the repository directory:

# 

# dotnet restore

# 

# dotnet test

# 

# Test Scenario

# 

# The automated test covers:

# 

# Navigating to the TransLink Bus Schedules page.

# 

# Searching for bus route 99.

# 

# Selecting the desired bus route.

# 

# Updating the schedule date to tomorrow.

# 

# Filtering schedules between 7:30 AM and 8:30 AM.

# 

# Selecting bus stop 50913.

# 

# Adding and renaming the stop as a favourite.

# 

# Validating the favourite in Manage My Favourites.

# 

# Framework Design

# 

# The project uses the Page Object Model to separate test scenarios, page interactions, element locators and reusable helper functions.

# 

# WebDriver initialization and cleanup are managed through a shared test fixture.

# 

# Test Reporting

# 

# Console messages provide execution details. Screenshots are automatically captured and attached to NUnit test results when a test fails.

# 

# Notes

# 

# The test uses a dynamically generated date to ensure that the schedule date remains relative to the execution date.

# 

# The route locator currently targets #99 - UBC Exchange, not #99 – UBC B-Line.

# 

# The browser runs in visible desktop mode using Google Chrome.

