using System;
using System.IO;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using NUnit.Framework;

namespace TranslinkSiteTest.HelperFunctions
{
    public static class ScreenshotHelper
    {
        public static void CaptureScreenshot(IWebDriver driver, string label)
        {
            string testName = TestContext.CurrentContext.Test.MethodName;
            string fileName = $"{testName}_{label}_{DateTime.Now:yyyy-MM-dd HH-mm-ss}.png";
            string filePath = Path.Combine(TestContext.CurrentContext.WorkDirectory, fileName);

            driver.TakeScreenshot().SaveAsFile(filePath);

            TestContext.AddTestAttachment(filePath, $"{label} Screenshot");

            Console.WriteLine($"Screenshot saved: {filePath}");
        }

        public static void GetFailedTestScreenshot(IWebDriver driver)
        {
            CaptureScreenshot(driver, "Failed");
        }
    }
}