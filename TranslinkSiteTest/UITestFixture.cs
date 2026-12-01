using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using TranslinkSiteTest.HelperFunctions;

namespace TranslinkSiteTest
{
    // Base class for initializing and cleaning up WebDriver
    // for all UI test cases through inheritance.
    public class UITestFixture
    {
        private const string Url = "https://www.translink.ca/";

        public IWebDriver driver;

        [SetUp]
        public void BeforeTest()
        {
            // Initialize Chrome browser
            driver = new ChromeDriver();

            // Maximize browser window
            driver.Manage().Window.Maximize();

            // Configure implicit wait
            driver.Manage().Timeouts().ImplicitWait =
                TimeSpan.FromSeconds(10);

            // Navigate to TransLink
            driver.Navigate().GoToUrl(Url);
        }

        [TearDown]
        public void TearDown()
        {
            if (driver == null)
                return;

            // Capture screenshot if the test fails
            if (TestContext.CurrentContext.Result.Outcome.Status
                == TestStatus.Failed)
            {
                try
                {
                    ScreenshotHelper.GetFailedTestScreenshot(driver);
                }
                catch (WebDriverException ex)
                {
                    Console.WriteLine(
                        $"Could not take failure screenshot: {ex.Message}");
                }
            }

            // Close and dispose of WebDriver
            try
            {
                driver.Quit();
            }
            catch (WebDriverException ex)
            {
                Console.WriteLine(
                    $"Could not quit WebDriver cleanly: {ex.Message}");
            }
            finally
            {
                driver.Dispose();
            }
        }
    }
}