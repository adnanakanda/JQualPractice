# Allure (.NET + NUnit) - Commands & Notes

## 1. Purpose

Quick reference for using Allure with this project (`Practice_JK-Allure`):
- run NUnit tests and produce Allure results
- generate/open Allure reports
- add steps/attachments in tests
- create custom Allure categories

Project config (`allureConfig.json`):

```json
{
  "allure": {
    "directory": "../../../allure-results"
  }
}
```

This writes results to the project `allure-results` folder when tests run.

---

## 2. Prerequisites

- .NET SDK installed (`dotnet --version`)
- NuGet package: `Allure.NUnit`
- Allure CLI installed (Scoop/Chocolatey/manual)
- Java/JDK available for Allure CLI (`JAVA_HOME` set)

Check:

```powershell
dotnet --version
allure --version
java -version
where.exe allure
```

If `allure` is installed but Java is missing, set `JAVA_HOME` (example):

```powershell
$env:JAVA_HOME = "C:\Program Files\Eclipse Adoptium\jdk-21.0.13.10002-hotspot"
$env:PATH = "$env:JAVA_HOME\bin;$env:PATH"
```

---

## 3. Common Commands

### Restore / Build

```powershell
dotnet restore Practice_JK-Allure.csproj
dotnet build Practice_JK-Allure.csproj -c Debug
```

### Run tests (creates `allure-results`)

Run all tests:

```powershell
dotnet test Practice_JK-Allure.csproj
```

Run a specific test:

```powershell
dotnet test --filter "Name=AccweatherWebTest"
```

Run demo outcome tests:

```powershell
dotnet test --filter "FullyQualifiedName~AllureOutcomeDemoTests"
```

Run with normal console logger:

```powershell
dotnet test Practice_JK-Allure.csproj --logger "console;verbosity=normal"
```

> Note: if tests fail intentionally, `dotnet test` returns a non-zero exit code. That is expected.

### Clean old results (recommended before a fresh report)

PowerShell:

```powershell
if (Test-Path allure-results) { Remove-Item -Recurse -Force allure-results }
if (Test-Path allure-report)  { Remove-Item -Recurse -Force allure-report }
```

CMD:

```bat
if exist allure-results rmdir /s /q allure-results
if exist allure-report  rmdir /s /q allure-report
```

### Generate report

```powershell
allure generate allure-results -o allure-report --clean
```

- `allure-results` = raw test result files
- `allure-report` = generated HTML report
- `--clean` removes old generated report output first

### Open report

```powershell
allure open allure-report
```

### Serve report (generate temp report and open)

```powershell
allure serve allure-results
```

### Typical local flow

```powershell
if (Test-Path allure-results) { Remove-Item -Recurse -Force allure-results }
dotnet test --filter "Name=AccweatherWebTest"
allure generate allure-results -o allure-report --clean
allure open allure-report
```

---

## 4. Allure Attributes / Steps (NUnit)

Common attributes:

```csharp
using Allure.NUnit;
using Allure.Net.Commons.Attributes;

[AllureNUnit]
[AllureFeature("AccuWeather")]
[AllureStory("Search city")]
internal class MyTests
{
    [Test]
    [AllureDescription("Example test")]
    public void MyTest() { }
}
```

### Step attribute

Use `[AllureStep]` on methods. Placeholders like `{location}` use method argument names.

```csharp
[AllureStep("Search for location: {location}")]
private void SearchForLocation(string location)
{
    // test action
}
```

### Attach file/screenshot from code

```csharp
using Allure.Net.Commons;

AllureApi.AddAttachment(
    "Failed Test Screenshot",
    "image/png",
    screenshotBytes,
    ".png");
```

Example (text/html attachment):

```csharp
AllureApi.AddAttachment(
    "Page Source",
    "text/html",
    System.Text.Encoding.UTF8.GetBytes(pageSource),
    ".html");
```

Tip: if an assertion is thrown inside an `[AllureStep]` method, Allure may show it as `broken` in some cases. Prefer putting the final `Assert.That(...)` in the test body and keep steps focused on actions/getters.

---

## 5. Custom Categories (Allure)

### What categories are

Allure report groups failures into **Categories** (e.g. Product defects / Test defects). You can add your own categories by creating a `categories.json` file.

### `categories.json` format

```json
[
  {
    "name": "Assertion failures",
    "matchedStatuses": ["failed"],
    "messageRegex": ".*Expected.*"
  },
  {
    "name": "UI element not found / timeout",
    "matchedStatuses": ["broken"],
    "traceRegex": ".*(NoSuchElementException|TimeoutException|ElementNotInteractableException).*"
  },
  {
    "name": "Browser / driver issues",
    "matchedStatuses": ["broken"],
    "traceRegex": ".*(WebDriverException|SessionNotCreatedException|ChromeDriver|invalid session).*"
  },
  {
    "name": "Skipped tests",
    "matchedStatuses": ["skipped"]
  }
]
```

Fields:
- `name` - category name shown in report
- `matchedStatuses` - optional: `failed`, `broken`, `passed`, `skipped`, `unknown`
- `messageRegex` - optional regex matched against failure message
- `traceRegex` - optional regex matched against stack trace
- `flaky` - optional boolean

Rule: first matching category wins (order matters).

### Where to put it

For **Allure CLI** (`allure generate`), place `categories.json` inside the results folder before generating:

```powershell
Copy-Item .\categories.json .\allure-results\categories.json -Force
allure generate allure-results -o allure-report --clean
```

Important: if you delete `allure-results` before a test run, copy `categories.json` again after tests run and before `allure generate`.

### Recommended project setup

1. Keep a template in the repo, e.g. `categories.json` (project root).
2. Copy it into `allure-results` before generating the report.

Example:

```powershell
dotnet test
Copy-Item .\categories.json .\allure-results\categories.json -Force
allure generate allure-results -o allure-report --clean
allure open allure-report
```

### Jenkins example

```groovy
bat 'copy categories.json allure-results\\categories.json'
allure includeProperties: false, jdk: '', results: [[path: 'allure-results']]
```

(Place this after tests produce `allure-results` and before the `allure(...)` publish step.)

---

## 6. Troubleshooting

- **`allure` not recognized**: install Allure CLI or add it to PATH.
- **Java error / JAVA_HOME not set**: set `JAVA_HOME` to a JDK and add `%JAVA_HOME%\bin` to PATH.
- **No results generated**: confirm `Allure.NUnit` is referenced, `[AllureNUnit]` is on the test class, and `allureConfig.json` is copied to output.
- **Old results mixed into report**: delete `allure-results` before running tests.
- **Broken instead of failed**: check if the assertion was thrown inside an `[AllureStep]` wrapped method.
- **Screenshot shows wrong timing**: capture before `driver.Quit()` and wait briefly for page/render state.
