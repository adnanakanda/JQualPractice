using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using System.Text;

namespace Selenium_Final_with_Accuweather.Selenium
{
    /// <summary>
    /// Demo fixture that intentionally produces every Allure result status:
    /// passed, failed, broken and skipped.
    ///
    /// It is marked [Explicit] so normal runs stay green. Run it with:
    /// dotnet test --filter "FullyQualifiedName~AllureOutcomeDemoTests"
    /// </summary>
    [AllureNUnit]
    [AllureFeature("Allure outcome demo")]
    [AllureOwner("ADNAN AKANDA")]
    [AllureTag("demo", "allure")]
    [AllureDescription("Intentionally creates passed, failed, broken and skipped results so the Allure report can show every status.")]
    //[Explicit("Run this fixture explicitly to generate all Allure result statuses.")]
    internal class AllureOutcomeDemoTests
    {
        [Test]
        [AllureStory("Passed")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureDescription("A normal passing test with a step and an attachment.")]
        public void PassedTest()
        {
            int actual = AllureApi.Step("Calculate 2 + 2", () => 2 + 2);

            AllureApi.AddAttachment(
                "calculation.txt",
                "text/plain",
                Encoding.UTF8.GetBytes($"2 + 2 = {actual}"),
                "txt");

            Assert.That(actual, Is.EqualTo(4), "The demo calculation should pass.");
        }

        [Test]
        [AllureStory("Failed")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureDescription("An assertion failure, reported by Allure as 'failed'.")]
        public void FailedTest()
        {
            int expected = 2;
            int actual = 1;

            Assert.That(
                actual,
                Is.EqualTo(expected),
                $"Intentional assertion failure: expected {expected}, but was {actual}.");
        }

        [Test]
        [AllureStory("Broken")]
        [AllureSeverity(SeverityLevel.normal)]
        [AllureDescription("An unexpected exception, reported by Allure as 'broken'.")]
        public void BrokenTest()
        {
            throw new InvalidOperationException(
                "Intentional exception: simulates an infrastructure or setup error.");
        }

        [Test]
        [AllureStory("Skipped")]
        [AllureSeverity(SeverityLevel.minor)]
        [AllureDescription("A runtime skip, reported by Allure as 'skipped'.")]
        public void SkippedAtRuntimeTest()
        {
            Assert.Ignore("Intentional runtime skip: this demo shows the Allure skipped status.");
        }
    }
}
