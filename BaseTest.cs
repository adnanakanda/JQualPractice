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

            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(Url);
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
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
