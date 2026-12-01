using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;

using System.Threading;
using TranslinkSiteTest.Locators;
using static TranslinkSiteTest.HelperFunctions.DateTimeGenerator;

namespace TranslinkSiteTest.Pages
{
    public class BusSchedulesPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public BusSchedulesPage(IWebDriver drv)
        {
            driver = drv;
            _ = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void HoverOnScheduleMapsLink()
        {
            new Actions(driver)
                .MoveToElement(driver.FindElement(BusSchedulePageLocators.Schedule_MapsLink))
                .Perform();
            Console.WriteLine("Hover On Schedule & Map Link");
        }

        public void ClickOnBusDropdown()
        {
            driver.FindElement(BusSchedulePageLocators.BusDropdownOption).Click();
            Console.WriteLine("Clicked on the Bus Dropdown Option");
        }

        public string GetPageTitle()
        {
            return driver.Title;
        }

        public string GetCurrentUrl()
        {
            return driver.Url;
        }

        public void EnterBusRoute(string busRoute)
        {
            driver.FindElement(BusSchedulePageLocators.FindScheduleSearchBox).SendKeys(busRoute);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(30);
            driver.FindElement(By.TagName("body")).Click(); //click outside to close any pop-up if it appears
        }

        public void ClickFindScheduleButton()
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click()", driver.FindElement(BusSchedulePageLocators.FindScheduleButton));
        }

        // dynamic XPath allow for any bus route direction input without hardcoding it 
        public void SelectClickDesiredBusRoute(string routeDirection)
        {
            string finalXpath = string.Format(BusSchedulePageLocators.RouteDirectionOption, routeDirection);
            driver.FindElement(By.XPath(finalXpath)).Click();
            Console.WriteLine($"Clicked on Bus route direction: {routeDirection}");
        }

        // date function generation with days as method arguement
        public void UpdateDateChoice(string days)
        {
            driver.FindElement(BusSchedulePageLocators.DateField).SendKeys(SystemDate(days)); //Call DateTimeGenerator 
            return;
        }

        public void EnterStartTime(string time)
        {
            driver.FindElement(BusSchedulePageLocators.StartTimeField).SendKeys(time);
        }

        public void EnterEndTime(string time)
        {            
            driver.FindElement(BusSchedulePageLocators.EndTimeField).SendKeys(time);           
        }

        public void ClickSearch()
        {
            driver.FindElement(BusSchedulePageLocators.SchedulesTimeFilterSearchButton).Click();    
        }

        // dynamic XPath allow for any bus stop input without hardcoding it 
        public void SelectDesiredBusStop (string stopNumber)
        {
            string finalXpath = string.Format(BusSchedulePageLocators.BusStopOption, stopNumber);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click()", driver.FindElement(By.XPath(finalXpath)));
        }

        public void ClickInforAddToFavLink()
        {
            driver.FindElement(BusSchedulePageLocators.AddToFavouriteButton).Click();
        }
        
        public void EnterAddToFavNamePopUp(string name)
        {
            driver.FindElement(BusSchedulePageLocators.AddToFavNameField).Clear();
            driver.FindElement(BusSchedulePageLocators.AddToFavNameField).SendKeys(name);
        }

        public void ClickAddToFavouritesNameButton()
        {
            driver.FindElement(BusSchedulePageLocators.AddToFavouriteNameConfirmButton).Click();    
        }

        public void ClickManageMyFavouritesLink()
        {
            driver.FindElement(BusSchedulePageLocators.ManageMyFavouritesLink).Click(); 
        }
    }
}

