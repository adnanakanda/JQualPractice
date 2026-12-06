using Allure.Net.Commons;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace Selenium_Final_with_Accuweather.Selenium
{
    internal abstract class BaseTest
    {
        protected IWebDriver driver = null!;
        protected WebDriverWait wait = null!;

        protected const string Url = "https://www.accuweather.com/";
        protected const string PreciseTextXpath = "//*[text()='{0}']";
        protected const string PartialTextXpath = "//*[contains(text(),'{0}')]";
        protected const string RelativePathFolder = @"..\Resources\";
        protected const int MaxWait = 10;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();

            wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(MaxWait));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(Url);
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
                {
                    CaptureFailureScreenshot();
                }
            }
            finally
            {
                driver?.Quit();
                driver?.Dispose();
            }
        }

        private void CaptureFailureScreenshot()
        {
            try
            {
                if (driver is not ITakesScreenshot screenshotDriver)
                {
                    return;
                }

                try
                {
                    wait.Until(_ =>
                    {
                        object? readyState = ((IJavaScriptExecutor)driver)
                            .ExecuteScript("return document.readyState");
                        return string.Equals(readyState?.ToString(), "complete", StringComparison.OrdinalIgnoreCase);
                    });
                }
                catch (WebDriverException)
                {
                    // Best-effort wait only; still capture whatever is on screen.
                }

                Screenshot screenshot = screenshotDriver.GetScreenshot();

                AllureApi.AddAttachment(
                    "Failed Test Screenshot",
                    "image/png",
                    screenshot.AsByteArray,
                    ".png");
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine(
                    $"Failed to capture or attach screenshot: {ex.Message}");
            }
        }

        protected IWebElement WaitForElementClickable(By locator)
        {
            return wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            })!;
        }

        protected IWebElement WaitForElementVisible(By locator)
        {
            return wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(locator);
                return element.Displayed ? element : null;
            })!;
        }
    }
}
