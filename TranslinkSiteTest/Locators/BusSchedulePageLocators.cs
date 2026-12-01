using OpenQA.Selenium;

namespace TranslinkSiteTest.Locators
{
    public static class BusSchedulePageLocators
    {
        public static readonly By Schedule_MapsLink = By.LinkText("Schedules and Maps");
        public static readonly By BusDropdownOption = By.LinkText("Bus");
        public static readonly By FindScheduleSearchBox = By.Id("find-schedule-searchbox");
        public static readonly By FindScheduleButton = By.XPath("//button[contains(text(), 'Find Schedule')]");
        public static readonly By DateField = By.XPath("//input[@type='date']");
        public static readonly By StartTimeField = By.XPath("//input[@type='time' and @name ='startTime']");
        public static readonly By EndTimeField = By.XPath("//input[@type='time' and @name ='endTime']");
        public static readonly By SchedulesTimeFilterSearchButton = By.XPath("//button[@type='submit' and @form ='SchedulesTimeFilter']");
        public static readonly By AddToFavouriteButton = By.XPath("//*[@id=\"information\"]//button[@data-infowindow='Add to Favourites']");
        public static readonly By AddToFavNameField = By.XPath("//input[@name='gtfsFavouriteKey']");
        public static readonly By AddToFavouriteNameConfirmButton = By.XPath("//button[@form='addGTFSFavourite']");
        public static readonly By ManageMyFavouritesLink = By.XPath("//a[normalize-space()='Manage my favourites']"); 

        public static readonly string BusStopOption = "//a[contains(@aria-label, '{0}')]"; 
        public static readonly string RouteDirectionOption = "//a[strong[contains(text(), '{0}')]]";


    }
}
