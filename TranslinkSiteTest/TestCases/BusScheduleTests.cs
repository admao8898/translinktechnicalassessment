using NUnit.Framework;
using OpenQA.Selenium;
using System;
using TranslinkSiteTest.Pages;

namespace TranslinkSiteTest.TestCases
{
    public class BusScheduleTests : UITestFixture
    {
        [TestCase(
            "99",
            "#99 - UBC Exchange",
            "0730AM",
            "0830AM",
            "50913",
            "99 UBC B-Line – Morning Schedule")]
        public void BusScheduleTestScenario(
            string routeNumber,
            string routeDestination,
            string startTime,
            string endTime,
            string stopNumber,
            string addToFavName)
        {
            BusSchedulesPage busSchedulePage = new(driver);

            // Step 2: Navigate to Bus Schedules
            busSchedulePage.HoverOverSchedulesAndMaps();
            busSchedulePage.ClickBusMenuOption();

            // Step 3: Validate Bus Schedules page
            Assert.That(driver.Url,
                Does.Contain("bus-schedules"),
                "Incorrect Bus Schedules URL");

            Assert.That(
                driver.FindElement(By.TagName("body")).Text,
                Does.Contain("Bus Schedules"),
                "Bus Schedules page did not load");

            Console.WriteLine("Bus Schedules page validated");

            // Steps 4-5: Search for bus route
            busSchedulePage.EnterBusRoute(routeNumber);
            busSchedulePage.ClickFindScheduleButton();

            // Step 6: Select desired route
            busSchedulePage.SelectBusRoute(
                routeDestination);

            // Step 7: Update schedule filters
            busSchedulePage.UpdateScheduleDate("1");
            busSchedulePage.EnterStartTime(startTime);
            busSchedulePage.EnterEndTime(endTime);

            Assert.That(busSchedulePage.GetSelectedDate(),
                Is.EqualTo(DateTime.Today.AddDays(1)
                    .ToString("yyyy-MM-dd")),
                "Incorrect schedule date");

            Assert.That(busSchedulePage.GetStartTime(),
                Is.EqualTo("07:30"),
                "Incorrect start time");

            Assert.That(busSchedulePage.GetEndTime(),
                Is.EqualTo("08:30"),
                "Incorrect end time");

            busSchedulePage.ClickSearch();

            // Step 8: Select bus stop
            busSchedulePage.SelectBusStop(stopNumber);

            // Step 9: Add stop to favourites
            busSchedulePage.ClickInforAddToFavLink();

            // Step 10: Rename and save favourite
            busSchedulePage.EnterAddToFavNamePopUp(addToFavName);
            busSchedulePage.ClickAddToFavouritesNameButton();

            // Step 11: Manage and validate favourites
            busSchedulePage.ClickManageMyFavouritesLink();

            Assert.That(
                driver.FindElement(By.TagName("body")).Text,
                Does.Contain(addToFavName),
                $"{addToFavName} is not present");

            Console.WriteLine(
                $"Verified that {addToFavName} was added to favourites.");
        }
    }
}