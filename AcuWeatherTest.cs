using Allure.Net.Commons.Attributes;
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
            AcceptCookies();

            SearchForLocation(LocationToSearch);

            SelectFirstSearchResult();

            string actualHeader = GetLocationHeaderText();

            Assert.That(
                actualHeader,
                Does.Contain(LocationToSearch),
                $"City name in header does not match. Expected: {LocationToSearch}, Actual: {actualHeader}");
        }

        [Test]
        [AllureDescription("Intentional failure demo: checks for the wrong city so the test fails and captures a screenshot.")]
        public void AccweatherWebTest_FailingAssertionDemo()
        {
            AcceptCookies();

            SearchForLocation(LocationToSearch);

            SelectFirstSearchResult();

            string actualHeader = GetLocationHeaderText();

            Assert.That(
                actualHeader,
                Does.Contain("Los Angeles"),
                $"Intentional failure demo. Expected header to contain: Los Angeles, Actual: {actualHeader}");
        }

        [AllureStep("Accept the cookie consent")]
        private void AcceptCookies()
        {
            WaitForElementClickable(AcceptCookiesBtn).Click();
        }

        [AllureStep("Search for location: {location}")]
        private void SearchForLocation(string location)
        {
            IWebElement searchInputField = WaitForElementVisible(SearchInput);

            searchInputField.SendKeys(location);
        }

        [AllureStep("Select the first search result")]
        private void SelectFirstSearchResult()
        {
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
        }

        [AllureStep("Get the location header text")]
        private string GetLocationHeaderText()
        {
            return wait.Until(driver =>
            {
                IWebElement element = driver.FindElement(LocationHeader);
                string text = element.Text.Trim();
                return element.Displayed && text.Length > 0 ? text : null;
            })!;
        }
    }
}
