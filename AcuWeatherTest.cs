using Allure.NUnit;
using OpenQA.Selenium;

namespace Selenium_Final_with_Accuweather.Selenium
{
    [AllureNUnit]
    internal class AccweatherTest : BaseTest
    {
        private static readonly By AcceptCookiesBtn = By.Id("ketch-banner-button-primary");

        private static readonly By SearchInput = By.CssSelector("input.search-input[name='query']");

        private static readonly By ResultContainer = By.XPath("//div[@class='results-container']");

        private static readonly By FirstSearchResult = By.XPath("//div[contains(@class, 'search-bar-result') and contains(@class, 'search-result')]");

        private static readonly By LocationHeader = By.XPath("//h1[contains(@class, 'header-loc')]");

        private const string LocationToSearch = "New York";

        [Test]
        public void AccweatherWebTest()
        {
            // Accept cookies
            WaitForElementClickable(AcceptCookiesBtn).Click();

            // Enter the location in the search field
            IWebElement searchInputField = WaitForElementVisible(SearchInput);

            searchInputField.SendKeys(LocationToSearch);

            // Wait for the search results and click the first result
            IWebElement firstSearchResultElement = wait.Until(driver =>
            {
                IWebElement container = driver.FindElement(ResultContainer);

                IWebElement? result = container.FindElements(FirstSearchResult)
                    .FirstOrDefault();

                return result != null && result.Displayed && result.Enabled
                    ? result
                    : null;
            })!;

            firstSearchResultElement.Click();

            // Verify the city name in the weather page header
            IWebElement cityWeatherHeader = WaitForElementVisible(LocationHeader);

            Assert.That(
                cityWeatherHeader.Text,
                Does.Contain(LocationToSearch),
                $"City name in header does not match. Expected: {LocationToSearch}, Actual: {cityWeatherHeader.Text}");
        }
    }
}
