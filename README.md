
# TransLink QA Technical Assessment

## **Overview**

This project demonstrates automated UI testing of the [TransLink website](https://www.translink.ca/) using **Selenium WebDriver, C# and NUnit**.

The automated test validates the end-to-end process of searching for a bus schedule, applying date and time filters, selecting a bus stop, and adding the selected stop to favourites.

---

## **Technologies & Frameworks**

| Technology | Purpose |
|---|---|
| **C#** | Programming language |
| **.NET 9** | Application framework |
| **Selenium WebDriver** | Browser automation |
| **NUnit** | Test execution and assertions |
| **Google Chrome** | Test browser |
| **Page Object Model (POM)** | Automation framework design |

---

## **Prerequisites**

Ensure the following are installed before running the automated test:

- **.NET 9 SDK**
- **Google Chrome**
- **Visual Studio 2022 or 2026** with .NET 9 support (optional)
- **Internet connection**

---

## **Test Execution**

### Visual Studio

1. Clone the repository.
2. Open `TranslinkTechnicalAssessment.sln` in Visual Studio.
3. Restore the NuGet packages.
4. Build the solution.
5. Navigate to **Test → Test Explorer**.
6. Click **Run All Tests**.

## **Automated Test Scenario**

The automated test covers the following end-to-end user journey:

1. Launch Google Chrome and navigate to the TransLink website.
2. Navigate to **Schedules and Maps → Bus**.
3. Validate that the Bus Schedules page has loaded.
4. Locate the bus schedule search field.
5. Search for bus route **99**.
6. Select **#99 - UBC Exchange**.
7. Update the schedule filters:
   - **Date:** Today's date + 1 day
   - **Start Time:** 7:30 AM
   - **End Time:** 8:30 AM
   - Click **Search**.
8. Locate and select bus stop **50913**.
9. Click **Add to favourites**.
10. Rename the favourite to **99 UBC B-Line – Morning Schedule** and save it.
11. Navigate to **Manage My Favourites** and validate that the newly added favourite is present.

---

## **Framework Design**

The automation framework follows the **Page Object Model (POM)** design pattern to improve code readability, maintainability and reusability.

| Component | Responsibility |
|---|---|
| **Test Cases** | Test scenarios and NUnit assertions |
| **Page Objects** | Browser interactions and page-specific methods |
| **Locators** | Centralized web element locators |
| **Helper Functions** | Reusable date generation and screenshot utilities |
| **UI Test Fixture** | WebDriver initialization and cleanup |

### Key Framework Features

- Reusable Page Objects and helper functions
- Parameterized test data using NUnit
- Dynamic XPath locators
- Dynamic date generation
- Centralized WebDriver configuration
- Automated failure screenshots
- Console logging for troubleshooting

---

## **Test Reporting & Failure Handling**

- **NUnit Assertions:** Validate expected test outcomes.
- **Console Logging:** Provide execution details and troubleshooting information.
- **Failure Screenshots:** Automatically capture and attach screenshots to NUnit test results when a test fails.
- **WebDriver Cleanup:** Close and dispose of the browser session after test execution.

---

## **Implementation Notes**

- **Dynamic Date:** The schedule date is calculated at runtime using today's date plus one day, eliminating the need for hardcoded dates.

- **Route Naming:** The route locator targets `#99 - UBC Exchange`, while the original technical assessment instructions reference `#99 – UBC B-Line`.

- **Browser Configuration:** Google Chrome runs in visible, maximized desktop mode.

- **Test Scope:** The framework focuses on the functional UI requirements outlined in the technical assessment.

---
