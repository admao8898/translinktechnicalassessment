using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework;
using OpenQA.Selenium;
using TranslinkSiteTest.Locators;
using TranslinkSiteTest.Pages;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace TranslinkSiteTest.TestCases
{
    public class BusScheduleTests : UITestFixture
    {
        [TestCase("99", "#99 - UBC Exchange", "07:30", "08:30", "50913", "99 UBC B-Line – Morning Schedule")]
        public void BusScheduleTestScenairo(string routeNumber, string routeDestination, string startTime, string endTime, string stopNumber, string addToFavName)
        {
            BusSchedulesPage busSchedulePage = new(driver);
            _ = new BusSchedulePageLocators();

            busSchedulePage.HoverOnScheduleMapsLink(); 
            busSchedulePage.ClickOnBusDropdown();

            // Validate URL
            Assert.Contains("bus-schedules",
                driver.Url,
                "URL doesn't contain 'bus-schedules'");

            // Validate Body Text Title
            Assert.Contains("Bus Schedules",
                driver.FindElement(By.TagName("body")).Text,
                "Page Isn't Bus Schdules");

            busSchedulePage.EnterBusRoute(routeNumber);
            busSchedulePage.ClickFindScheduleButton();

            busSchedulePage.SelectClickDesiredBusRoute(routeDestination);
            busSchedulePage.UpdateDateChoice("1");

            busSchedulePage.EnterStartTime(startTime);
            busSchedulePage.EnterEndTime(endTime);

            busSchedulePage.ClickSearch();

            busSchedulePage.SelectDesiredBusStop(stopNumber);
            busSchedulePage.ClickInforAddToFavLink();

            busSchedulePage.EnterAddToFavNamePopUp(addToFavName);
            busSchedulePage.ClickAddToFavouritesNameButton();   

            busSchedulePage.ClickManageMyFavouritesLink();

            Assert.Contains(addToFavName,
                driver.FindElement(By.TagName("body")).Text,
                $"{addToFavName} is not present");

        }
    }
}
