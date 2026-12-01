using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using TranslinkSiteTest.Locators;
using static TranslinkSiteTest.HelperFunctions.DateTimeGenerator;

namespace TranslinkSiteTest.Pages
{
    public class BusSchedulesPage(IWebDriver driver)
    {
        private readonly IWebDriver driver = driver;

        public void HoverOverSchedulesAndMaps()
        {
            new Actions(driver)
                .MoveToElement(driver.FindElement(BusSchedulePageLocators.Schedule_MapsLink))
                .Perform();
            Console.WriteLine("Hover On Schedule & Map Link");
        }

        public void ClickBusMenuOption()
        {
            driver.FindElement(BusSchedulePageLocators.BusDropdownOption).Click();
            Console.WriteLine("Clicked on the Bus Dropdown Option");
        }

        public void EnterBusRoute(string busRoute)
        {
            driver.FindElement(BusSchedulePageLocators.FindScheduleSearchBox).SendKeys(busRoute);
            driver.FindElement(By.TagName("body")).Click(); //click outside to close any pop-up if it appears
        }

        public void ClickFindScheduleButton()
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click()", driver.FindElement(BusSchedulePageLocators.FindScheduleButton));
        }

        // dynamic XPath allow for any bus route direction input without hardcoding it 
        public void SelectBusRoute(string routeDirection)
        {
            string finalXpath = string.Format(BusSchedulePageLocators.RouteDirectionOption, routeDirection);
            driver.FindElement(By.XPath(finalXpath)).Click();
            Console.WriteLine($"Clicked on Bus route direction: {routeDirection}");
        }

        // date function generation with days as method arguement
        public void UpdateScheduleDate(string days)
        {
            driver.FindElement(BusSchedulePageLocators.DateField).SendKeys(GetAdjustedDate(days)); //Call DateTimeGenerator 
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
        public void SelectBusStop (string stopNumber)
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

        public string GetSelectedDate()
        {
            return driver.FindElement(BusSchedulePageLocators.DateField)
                         .GetDomProperty("value");
        }
        public string GetStartTime()
        {
            return driver.FindElement(BusSchedulePageLocators.StartTimeField)
                         .GetDomProperty("value");
        }
        public string GetEndTime()
        {
            return driver.FindElement(BusSchedulePageLocators.EndTimeField)
                         .GetDomProperty("value");
        }
    }
}

