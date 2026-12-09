# Allure Notes (.NET + NUnit)

## 1. What Allure gives you

- **Raw results**: `allure-results/` (JSON/XML/attachments produced during test run)
- **HTML report**: `allure-report/` (generated from raw results by Allure CLI)

`dotnet test` creates raw results (when Allure adapter is configured).  
`allure generate` creates the HTML report.

---

## 2. Project setup (this practice project)

**NuGet package**
- `Allure.NUnit`

**Config file:** `allureConfig.json` (copied to output)

```json
{
  "allure": {
    "directory": "../../../allure-results"
  }
}
```

This writes results to the project `allure-results` folder.

**Test class**

```csharp
using Allure.NUnit;
using Allure.Net.Commons.Attributes;

[AllureNUnit]
internal class MyTests
{
    [Test]
    public void MyTest() { }
}
```

**.gitignore** (recommended)
```gitignore
allure-results/
allure-report/
```

---

## 3. Commands

### Check tools

```powershell
dotnet --version
allure --version
java -version
where.exe allure
```

If Java is missing for Allure CLI:

```powershell
$env:JAVA_HOME = "C:\Program Files\Eclipse Adoptium\jdk-21.0.13.10002-hotspot"
$env:PATH = "$env:JAVA_HOME\bin;$env:PATH"
```

### Restore / build

```powershell
dotnet restore Practice_JK-Allure.csproj
dotnet build Practice_JK-Allure.csproj -c Debug
```

### Run tests

```powershell
# all tests
dotnet test Practice_JK-Allure.csproj

# specific test
dotnet test --filter "Name=AccweatherWebTest"

# demo outcome tests
dotnet test --filter "FullyQualifiedName~AllureOutcomeDemoTests"

# normal console output
dotnet test Practice_JK-Allure.csproj --logger "console;verbosity=normal"
```

> Failed tests return non-zero exit code from `dotnet test` (expected for intentional failures).

### Clean old results (fresh run)

```powershell
if (Test-Path allure-results) { Remove-Item -Recurse -Force allure-results }
if (Test-Path allure-report)  { Remove-Item -Recurse -Force allure-report }
```

CMD:
```bat
if exist allure-results rmdir /s /q allure-results
if exist allure-report  rmdir /s /q allure-report
```

### Generate / open report

```powershell
# generate HTML report
allure generate allure-results -o allure-report --clean

# open generated report
allure open allure-report

# generate temp report and serve
allure serve allure-results
```

### Typical local flow

```powershell
Remove-Item -Recurse -Force allure-results -ErrorAction SilentlyContinue
dotnet test --filter "Name=AccweatherWebTest"
Copy-Item .\categories.json .\allure-results\categories.json -Force
Copy-Item .\environment.properties .\allure-results\environment.properties -Force
allure generate allure-results -o allure-report --clean
allure open allure-report
```

---

## 4. Steps and attachments (practice)

### `[AllureStep]`

Use on methods. `{location}` uses the method parameter name.

```csharp
[AllureStep("Search for location: {location}")]
private void SearchForLocation(string location)
{
    try
    {
        IWebElement searchInputField = WaitForElementVisible(SearchInput);
        searchInputField.SendKeys(location);
    }
    catch (Exception)
    {
        CaptureFailureEvidence($"Search for location: {location}");
        throw;
    }
}
```

### Attach screenshot / file

```csharp
using Allure.Net.Commons;

AllureApi.AddAttachment(
    "Failed Test Screenshot",
    "image/png",
    screenshot.AsByteArray,
    ".png");

AllureApi.AddAttachment(
    "Failed Test Page Source",
    "text/html",
    Encoding.UTF8.GetBytes(pageSource),
    ".html");
```

### Practice notes

- Capture screenshot **before** `driver.Quit()`.
- If UI may not be fully rendered, wait briefly (e.g. `document.readyState == complete`) before screenshot.
- Keep final `Assert.That(...)` in the test body when possible. An assertion thrown inside an `[AllureStep]` method can appear as **broken** instead of **failed** in Allure.
- Add try/catch in step methods when you want attachments to appear under the failing step, then `throw`.

---

## 5. Custom categories (`categories.json`)

Categories group test failures in the report (Categories tab).

### Example `categories.json`

```json
[
  {
    "name": "Assertion failures",
    "matchedStatuses": ["failed"],
    "messageRegex": ".*(AssertionException|Expected.*But was|Assertion failed).*"
  },
  {
    "name": "Failed tests (other)",
    "matchedStatuses": ["failed"]
  },
  {
    "name": "Ignored / skipped tests",
    "matchedStatuses": ["skipped"]
  },
  {
    "name": "UI element not found / timeout",
    "matchedStatuses": ["broken"],
    "traceRegex": ".*(NoSuchElementException|TimeoutException|ElementNotInteractableException|StaleElementReferenceException).*"
  },
  {
    "name": "Browser / WebDriver issues",
    "matchedStatuses": ["broken"],
    "traceRegex": ".*(WebDriverException|SessionNotCreatedException|ChromeDriverException|invalid session id).*"
  }
]
```

### Fields

- `name` - category name shown in report
- `matchedStatuses` - optional list: `failed`, `broken`, `skipped`, `passed`, `unknown`
- `messageRegex` - optional regex matched against error message
- `traceRegex` - optional regex matched against stack trace
- `flaky` - optional boolean

**Order matters:** first matching rule wins.  
Put a specific rule before a generic one (e.g. assertion failures before generic failed tests).

### How to use

`allure generate` reads `categories.json` from the **results folder**.

```powershell
Copy-Item .\categories.json .\allure-results\categories.json -Force
allure generate allure-results -o allure-report --clean
```

Do this **before generating the report**. If you delete `allure-results` before tests, copy it again after the test run.

### Jenkins

```groovy
bat 'copy categories.json allure-results\\categories.json'
allure includeProperties: false, jdk: '', results: [[path: 'allure-results']]
```

### Common question

`[AllureStory("Skipped")]` does **not** make a category match.  
Category matching is based on result status/message/trace (e.g. `matchedStatuses: ["skipped"]`), not story labels.

---

## 6. Environment info (`environment.properties`)

Allure shows environment details in the report (Environment widget).

### File format

`environment.properties` uses `key=value` lines:

```properties
Browser=Chrome
Browser.Mode=Headed
OS=Windows
Environment=QA
Base.Url=https://www.accuweather.com/
Framework=.NET + NUnit + Selenium
Allure.Adapter=Allure.NUnit
```

You can also use `environment.xml`, but `environment.properties` is simpler.

### Where to put it

Place it in `allure-results` before generating the report:

```powershell
Copy-Item .\environment.properties .\allure-results\environment.properties -Force
allure generate allure-results -o allure-report --clean
```

Same rule as categories: if `allure-results` is cleaned/deleted, copy it again after tests run and before report generation.

### Suggested project practice

Keep template files in repo root:
- `categories.json`
- `environment.properties`

Then copy both before generating:

```powershell
dotnet test
Copy-Item .\categories.json .\allure-results\categories.json -Force
Copy-Item .\environment.properties .\allure-results\environment.properties -Force
allure generate allure-results -o allure-report --clean
```

### Jenkins example

```groovy
bat '''
  copy categories.json allure-results\\categories.json
  copy environment.properties allure-results\\environment.properties
'''
allure includeProperties: false, jdk: '', results: [[path: 'allure-results']]
```

---

## 7. Quick troubleshooting

| Issue | Cause / fix |
|---|---|
| `allure` not recognized | Install Allure CLI or fix PATH |
| Java/JAVA_HOME error | Set `JAVA_HOME` to JDK and add `bin` to PATH |
| No results generated | Missing `Allure.NUnit`, missing `[AllureNUnit]`, or config not copied |
| Old results in report | Delete `allure-results` before test run |
| Report generated but categories missing | `categories.json` was not in `allure-results` before `allure generate` |
| Environment widget empty | `environment.properties` not copied into `allure-results` |
| Test shows `broken` not `failed` | Assertion may have been thrown inside `[AllureStep]` wrapper |
| Screenshot missing/wrong page | Capture before quit; wait for page render/state |

---

## 8. Minimal cheat sheet

```powershell
# clean
Remove-Item -Recurse -Force allure-results,allure-report -ErrorAction SilentlyContinue

# test
dotnet test --filter "Name=AccweatherWebTest"

# add report metadata
Copy-Item .\categories.json .\allure-results\categories.json -Force
Copy-Item .\environment.properties .\allure-results\environment.properties -Force

# report
allure generate allure-results -o allure-report --clean
allure open allure-report
```
