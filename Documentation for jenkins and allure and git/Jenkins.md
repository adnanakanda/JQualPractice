# Jenkins Pipeline Examples: Full and Simplified .NET + Allure

## 1. Purpose

This document includes two Declarative Pipeline examples:

1.  **Full practice pipeline** --- parameters, weekday schedule,
    environment checks, restore/build/test stages, Allure result
    verification, and post-build reporting.
2.  **Simplified pipeline** --- .NET restore/build, automated test
    execution, and post-build Allure publishing, ZIP archiving, and
    email notification.

Both examples target a Windows Jenkins agent because they use `bat`,
Windows paths, and PowerShell.

## 2. Important: build vs. test vs. report

A .NET `build` compiles the project. It does not normally execute NUnit
tests or create Allure result files. The test runner creates
`allure-results` when tests execute and the Allure adapter is
configured.

The simplified pipeline therefore has two stages: - **Build .NET
Project:** restore NuGet dependencies and compile the project. - **Run
Automated Tests:** execute NUnit tests; the Allure adapter writes result
files.

The Jenkins Allure plugin publishes the report from those result files
in `post`. The ZIP archive and email are also post-build actions.

------------------------------------------------------------------------

## 3. Full Jenkinsfile (current practice pipeline)

``` groovy
pipeline {
    agent any
    parameters {
        choice(name: 'BROWSER', choices: ['Chrome', 'Firefox', 'Edge'], description: 'Select the browser for test execution')
        choice(name: 'TEST_CATEGORY', choices: ['ALL', 'UI', 'API'], description: 'Select which category of tests to execute')
        choice(name: 'TEST_ENVIRONMENT', choices: ['QA', 'Staging', 'Production'], description: 'Select the target environment')
        booleanParam(name: 'HEADLESS', defaultValue: true, description: 'Run browser tests in headless mode')
    }
    triggers { cron('H 9 * * 1-5') }
    stages {
        stage('Display Parameters') {
            steps {
                echo "Selected Browser: ${params.BROWSER}"
                echo "Selected Test Category: ${params.TEST_CATEGORY}"
                echo "Selected Environment: ${params.TEST_ENVIRONMENT}"
                echo "Headless Mode: ${params.HEADLESS}"
            }
        }
        stage('Welcome') {
            steps {
                echo 'Welcome to my Jenkins pipeline!'
                echo 'Starting automation test execution...'
            }
        }
        stage('Check Environment') {
            steps {
                echo 'Checking build environment...'
                bat 'whoami'
                bat 'git --version'
                withDotNet(sdk: 'dotnet_10') {
                    bat 'where.exe dotnet'
                    bat 'dotnet --version'
                    bat 'dotnet --info'
                }
                script {
                    def allureHome = tool 'allure'
                    echo "Allure installation: ${allureHome}"
                    bat "\\"${allureHome}\\bin\\allure.bat\\" --version"
                }
            }
        }
        stage('Restore Dependencies') {
            steps {
                echo 'Restoring project dependencies...'
                withDotNet(sdk: 'dotnet_10') {
                    bat 'dotnet restore Practice_JK-Allure.csproj'
                }
            }
        }
        stage('Build Project') {
            steps {
                echo 'Building the automation project...'
                withDotNet(sdk: 'dotnet_10') {
                    bat 'dotnet build Practice_JK-Allure.csproj --no-restore'
                }
            }
        }
        stage('Clean Previous Allure Results') {
            steps {
                echo 'Removing previous Allure results...'
                bat \x27\x27\x27
                    if exist allure-results (
                        rmdir /s /q allure-results
                    )
                \x27\x27\x27
            }
        }
        stage('Run Automated Tests') {
            steps {
                echo 'Executing NUnit automated tests...'
                withDotNet(sdk: 'dotnet_10') {
                    script {
                        def testExitCode = bat(
                            script: \x27\x27\x27
                                dotnet test Practice_JK-Allure.csproj --no-build --logger "console;verbosity=normal"
                            \x27\x27\x27,
                            returnStatus: true
                        )
                        if (testExitCode != 0) {
                            unstable("Automated tests reported failures. Exit code: ${testExitCode}. Check the Allure report.")
                        } else {
                            echo 'All automated tests passed!'
                        }
                    }
                }
            }
        }
        stage('Verify Allure Results') {
            steps {
                echo 'Verifying generated Allure results...'
                bat \x27\x27\x27
                    if not exist allure-results (
                        echo ERROR: Allure results directory was not generated.
                        exit /b 1
                    )
                    dir allure-results
                \x27\x27\x27
            }
        }
        stage('Pipeline Complete') {
            steps { echo 'Automation pipeline execution completed!' }
        }
    }
    post {
        always {
            script {
                if (fileExists('allure-results')) {
                    echo 'Publishing Allure report...'
                    allure(includeProperties: false, jdk: '', results: [[path: 'allure-results']])
                    echo 'Creating Allure results ZIP...'
                    bat \x27\x27\x27
                        powershell -NoProfile -ExecutionPolicy Bypass -Command "Compress-Archive -Path 'allure-results\\*' -DestinationPath 'allure-results.zip' -Force"
                    \x27\x27\x27
                    echo 'Archiving Allure results...'
                    archiveArtifacts(artifacts: 'allure-results.zip', fingerprint: true)
                    echo 'Sending Allure report email...'
                    emailext(
                        to: 'adnan54990@gmail.com',
                        subject: "Allure Report - Build #${env.BUILD_NUMBER}",
                        body: """
                            Automation test execution completed.

                            Jenkins Build:
                            ${env.BUILD_URL}

                            Please find the Allure results ZIP attached.
                        """,
                        attachmentsPattern: 'allure-results.zip'
                    )
                } else {
                    echo 'Allure results not found. Skipping report generation and ZIP attachment.'
                    emailext(
                        to: 'adnan54990@gmail.com',
                        subject: "Jenkins Build #${env.BUILD_NUMBER} - ${currentBuild.currentResult}",
                        body: """
                            Automation pipeline execution finished.

                            Status: ${currentBuild.currentResult}

                            Jenkins Build:
                            ${env.BUILD_URL}

                            No Allure results were generated.
                        """
                    )
                }
            }
        }
        cleanup {
            echo 'Cleaning Jenkins workspace...'
            deleteDir()
        }
    }
}
```

### Explanation of the full pipeline

  ---------------------------------------------------------------------------------
  Area                    Stage / block                     What it does
  ----------------------- --------------------------------- -----------------------
  Agent                   `agent any`                       Lets Jenkins select an
                                                            available agent that
                                                            supports the Windows
                                                            commands and required
                                                            tools.

  Parameters              `parameters`                      Adds build-time choices
                                                            for browser, test
                                                            category, environment,
                                                            and headless mode.

  Schedule                `triggers`                        Runs on weekdays using
                                                            `H 9 * * 1-5`; Jenkins
                                                            selects a stable minute
                                                            within the 9 AM hour.

  Information             `Display Parameters`              Prints selected
                                                            parameter values in the
                                                            build log.

  Introduction            `Welcome`                         Prints start-up
                                                            messages.

  Prerequisites           `Check Environment`               Checks Windows user,
                                                            Git, .NET SDK, and
                                                            Allure CLI
                                                            installation.

  Dependencies            `Restore Dependencies`            Runs `dotnet restore`
                                                            to resolve/download
                                                            NuGet dependencies.

  Compilation             `Build Project`                   Compiles the `.csproj`
                                                            without restoring
                                                            again.

  Cleanup                 `Clean Previous Allure Results`   Deletes old results so
                                                            they are not mixed with
                                                            the current test run.

  Test execution          `Run Automated Tests`             Runs NUnit tests.
                                                            `returnStatus: true`
                                                            captures the exit code
                                                            and lets the pipeline
                                                            mark the build
                                                            `UNSTABLE` while
                                                            continuing to
                                                            reporting.

  Validation              `Verify Allure Results`           Checks that
                                                            `allure-results` exists
                                                            and lists its contents.

  Completion              `Pipeline Complete`               Prints a completion
                                                            message.

  Post-build              `post { always { ... } }`         Runs after the stages
                                                            even if a stage fails.
                                                            Publishes the report,
                                                            creates a ZIP, archives
                                                            it, and emails it when
                                                            results exist.
                                                            Otherwise, it sends a
                                                            no-results email.

  Final cleanup           `post { cleanup { ... } }`        Deletes the workspace
                                                            after the post-build
                                                            actions.
  ---------------------------------------------------------------------------------

### Original post-build actions

1.  `fileExists('allure-results')` checks whether test result files
    exist.
2.  `allure(...)` invokes the Jenkins Allure plugin to publish the
    report.
3.  PowerShell `Compress-Archive` creates `allure-results.zip`.
4.  `archiveArtifacts` stores the ZIP with the Jenkins build and
    fingerprints it.
5.  `emailext` emails the ZIP and Jenkins build URL.
6.  If results are missing, a separate email is sent without an
    attachment.
7.  `deleteDir()` removes the workspace after reporting and email
    operations.

### Notes about the original pipeline

-   The four parameters are printed but are **not currently used to
    change the test command**. Selecting Firefox or API does not
    configure/filter tests unless the test command or test code consumes
    those values.
-   `dotnet test` uses `returnStatus: true`; a non-zero test exit code
    marks the build `UNSTABLE` and allows the report/email steps to
    continue.
-   A failing `bat` step during restore or build normally fails the
    stage and skips later stages, but `post { always { ... } }` still
    runs.
-   The Allure Jenkins plugin, Email Extension plugin, configured Allure
    installation, .NET SDK tool named `dotnet_10`, and SMTP settings
    must be available.
-   The ZIP contains the **raw Allure result files**, not the generated
    HTML report directory. The Jenkins-published report is accessed
    through the Jenkins build.
-   `cleanup` runs after `always`, so report publication, archiving, and
    email must happen before the workspace is deleted.

------------------------------------------------------------------------

## 4. Simplified Jenkinsfile

### Design

This version removes practice-only parameters, the schedule, welcome
messages, environment diagnostics, and the separate result-verification
stage. It starts when the configured upstream application-build job
finishes successfully. It keeps the essential workflow:

1.  Trigger from the successful upstream application build.
2.  Restore and build the .NET project.
3.  Run automated tests to produce Allure results.
4.  In `post`, publish the report, ZIP the raw results, archive the ZIP,
    and email it.

### Simplified Jenkinsfile

``` groovy
pipeline {
    agent any

    // Start this automation pipeline only when the upstream job succeeds.
    // Replace 'Build-Application' with the exact Jenkins job name/path.
    triggers {
        upstream(
            upstreamProjects: 'Build-Application',
            threshold: hudson.model.Result.SUCCESS
        )
    }

    stages {
        stage('Build .NET Project') {
            steps {
                echo 'Restoring and building the .NET automation project...'
                withDotNet(sdk: 'dotnet_10') {
                    bat 'dotnet restore Practice_JK-Allure.csproj'
                    bat 'dotnet build Practice_JK-Allure.csproj --no-restore'
                }
            }
        }
        stage('Run Automated Tests') {
            steps {
                echo 'Running NUnit tests and generating Allure results...'
                withDotNet(sdk: 'dotnet_10') {
                    bat 'dotnet test Practice_JK-Allure.csproj --no-build --logger "console;verbosity=normal"'
                }
            }
        }
    }
    post {
        always {
            script {
                if (fileExists('allure-results')) {
                    echo 'Generating and publishing the Allure report...'
                    allure(includeProperties: false, jdk: '', results: [[path: 'allure-results']])
                    echo 'Creating ZIP archive of Allure results...'
                    bat \x27\x27\x27
                        powershell -NoProfile -ExecutionPolicy Bypass -Command "Compress-Archive -Path 'allure-results\\*' -DestinationPath 'allure-results.zip' -Force"
                    \x27\x27\x27
                    echo 'Archiving Allure results in Jenkins...'
                    archiveArtifacts(artifacts: 'allure-results.zip', fingerprint: true)
                    echo 'Emailing the Allure results...'
                    emailext(
                        to: 'adnan54990@gmail.com',
                        subject: "Allure Report - Build #${env.BUILD_NUMBER} - ${currentBuild.currentResult}",
                        body: """
                            The automation test execution has completed.

                            Build status: ${currentBuild.currentResult}

                            Jenkins build:
                            ${env.BUILD_URL}

                            The Allure results ZIP is attached.
                        """,
                        attachmentsPattern: 'allure-results.zip'
                    )
                } else {
                    echo 'No allure-results directory was found. Report generation and ZIP attachment are skipped.'
                    emailext(
                        to: 'adnan54990@gmail.com',
                        subject: "Jenkins Build #${env.BUILD_NUMBER} - ${currentBuild.currentResult}",
                        body: """
                            The automation pipeline has completed.

                            Build status: ${currentBuild.currentResult}

                            Jenkins build:
                            ${env.BUILD_URL}

                            No Allure results were generated, so no report ZIP is attached.
                        """
                    )
                }
            }
        }
        cleanup {
            echo 'Cleaning Jenkins workspace...'
            deleteDir()
        }
    }
}
```

### Upstream trigger: how this pipeline starts

The `triggers { upstream(...) }` block above makes this simplified
automation pipeline the **downstream job**. It does not build the
application itself and does not create or run the upstream job. It
listens for a separate Jenkins job named `Build-Application`.

With `threshold: hudson.model.Result.SUCCESS`:

| Upstream job result | Does this automation pipeline start? |
|---|---|
| `SUCCESS` | Yes |
| `UNSTABLE` | No |
| `FAILURE` | No |
| `ABORTED` | No |

Replace `Build-Application` with the exact upstream Jenkins job name.
For a job inside a folder, use its full Jenkins path, for example
`Applications/Build-Application`.

You need two Jenkins jobs, but not necessarily two Jenkinsfiles:

1. **Upstream job (`Build-Application`)** — builds the application. It
   can be a Pipeline job with its own Jenkinsfile, or a Freestyle job
   configured in Jenkins.
2. **Downstream job (this automation pipeline)** — runs the NUnit tests
   and publishes Allure results, archives the ZIP, and sends the email.

If the upstream job is a Pipeline job, a minimal illustrative
Jenkinsfile could look like this. Replace the placeholder command with
your actual application build command:

```groovy
pipeline {
    agent any

    stages {
        stage('Build Application') {
            steps {
                echo 'Building the application...'
                // Add the real application checkout/build commands here.
            }
        }
    }
}
```

The downstream trigger must be configured in the downstream job. Run
the downstream job once after adding the trigger so Jenkins can register
the updated job configuration. Then run the upstream job to test the
connection. If the upstream job fails, this `SUCCESS` threshold prevents
the downstream automation job from starting.

### Explanation of the simplified pipeline

  --------------------------------------------------------------------------------------
  Area                    Stage / block                    What it does
  ----------------------- -------------------------------- -----------------------------
  Agent                   `agent any`                      Runs on an available agent
                                                           meeting the Windows/tool
                                                           requirements.

  Build                   `Build .NET Project`             Restores NuGet dependencies
                                                           and compiles
                                                           `Practice_JK-Allure.csproj`
                                                           using the configured .NET 10
                                                           SDK.

  Test                    `Run Automated Tests`            Runs NUnit tests without
                                                           rebuilding. The Allure
                                                           adapter should generate
                                                           `allure-results`.

  Post-build              `post { always { ... } }`        Handles report publishing,
                                                           ZIP creation, artifact
                                                           archiving, and email
                                                           notification regardless of
                                                           the final pipeline status.

  Conditional reporting   `fileExists('allure-results')`   Runs report steps only when
                                                           result files exist.

  Allure                  `allure(...)`                    Publishes the Allure report
                                                           in Jenkins.

  ZIP                     `Compress-Archive`               Creates `allure-results.zip`
                                                           from the raw result files.

  Artifact                `archiveArtifacts`               Attaches the ZIP to the
                                                           Jenkins build for later
                                                           download.

  Email                   `emailext`                       Sends the build status, build
                                                           URL, and ZIP attachment; if
                                                           results are missing, sends a
                                                           notification without an
                                                           attachment.

  Cleanup                 `cleanup`                        Deletes the workspace after
                                                           post-build processing.
  --------------------------------------------------------------------------------------

------------------------------------------------------------------------

## 5. What changed in the simplified version?

  -----------------------------------------------------------------------
  Removed or changed                  Reason
  ----------------------------------- -----------------------------------
  Browser, category, environment, and They are not consumed by the
  headless parameters                 current test command. Add them back
                                      when they are wired into test
                                      execution.

  Weekday cron trigger                Keeps the example focused on manual
                                      or externally triggered builds.

  Welcome and parameter-display       Informational only; not required
  stages                              for build/test/report.

  Environment diagnostic stage        Useful for troubleshooting, but not
                                      required on every normal run once
                                      the agent is configured.

  Separate restore and build stages   Combined into one stage while
                                      retaining both commands.

  Clean-results stage                 Omitted for brevity. If the
                                      workspace is reused, add cleanup
                                      before testing to prevent stale
                                      results being included.

  Verify-results stage                The `fileExists` check in `post`
                                      handles the no-results case.

  Pipeline-complete stage             Build status and email provide
                                      completion information.
  -----------------------------------------------------------------------

## 6. Jenkins configuration checklist

-   [ ] The Jenkins agent is Windows because the examples use `bat` and
    PowerShell.
-   [ ] The .NET SDK tool named `dotnet_10` is configured.
-   [ ] `Practice_JK-Allure.csproj` exists in the workspace root, or
    commands use its correct relative path.
-   [ ] The project has the required NUnit and Allure adapter/reporting
    packages configured.
-   [ ] Tests generate result files under `allure-results`.
-   [ ] The Jenkins Allure plugin and its required Allure CLI
    installation are configured.
-   [ ] The Email Extension plugin is installed.
-   [ ] Jenkins SMTP settings are configured and email delivery has been
    tested.
-   [ ] The recipient address in `emailext` is correct.

## 7. Optional improvement: clean old results

If Jenkins reuses the same workspace, old files can remain between
builds. Add this stage immediately before `Run Automated Tests` to
ensure the report contains only the current run's results:

``` groovy
stage('Clean Previous Allure Results') {
    steps {
        bat '''
            if exist allure-results (
                rmdir /s /q allure-results
            )
        '''
    }
}
```

## 8. Recommended starting point

Use the **simplified Jenkinsfile** as the starting point:

-   **Stages** perform build and test execution.
-   **Post-build actions** publish/package results, archive the ZIP, and
    send the notification.
-   **Cleanup** runs last, after reporting and artifact operations.

Once it works reliably, you can reintroduce browser/category/environment
parameters and pass them to the .NET test project using test run
parameters, environment variables, or command-line filters.

------------------------------------------------------------------------

## 9. Upstream build job -> downstream test job (two pipelines)

This pattern splits responsibilities into two Jenkins Pipeline jobs:

- **Job 1 (Upstream): Build-Application** - detects Git changes, checks out source, restores dependencies, and builds the application. It triggers the test job only after a successful build.
- **Job 2 (Downstream): Jenkins-Practice ppl** - runs NUnit tests, generates/publishes the Allure report, archives the ZIP, and emails the result.

Why this is useful:
- Build failures stop early (no test/report run on a broken build).
- Test/reporting logic stays separate from build logic.
- The test job can also be run manually when needed.

### 9.1 Flow

1. A commit is pushed to GitHub.
2. **Build-Application** polls SCM (pollSCM) and detects the change (no webhook required).
3. Build-Application checks out code, restores, and builds.
4. If the build is **SUCCESS**, Build-Application triggers **Jenkins-Practice ppl** (wait: false).
5. Jenkins-Practice ppl checks out code, runs tests, publishes Allure, archives llure-results.zip, and emails the result.
6. If the build fails, the downstream test job is **not** triggered.

### 9.2 Jenkins job configuration

#### Job 1: Build-Application (upstream)
- **New Item** -> **Pipeline** (name: Build-Application)
- **Pipeline** -> Definition: Pipeline script from SCM
  - SCM: Git
  - Repository URL: https://github.com/adnanakanda/JQualPractice.git
  - Branch Specifier: */jenkins-build-pipeline (or the branch that contains Jenkinsfile.build)
  - Script Path: Jenkinsfile.build
- **Build Triggers:** no webhook needed. pollSCM is defined in the Jenkinsfile; run the job once after saving so Jenkins registers the poll schedule.
- Tools required: .NET SDK tool named dotnet_10.

#### Job 2: Jenkins-Practice ppl (downstream, existing)
- **Pipeline script from SCM**, same repository.
- Branch/script path should point to the branch containing the test Jenkinsfile (for example */Practice-Branch, Script Path Jenkinsfile).
- **No SCM polling / no webhook trigger** here - it is triggered by Build-Application.
- Tools/plugins required: dotnet_10, Allure commandline tool named llure, Allure Jenkins plugin, Email Extension plugin, SMTP configured.

### 9.3 Upstream Jenkinsfile (Jenkinsfile.build)

This is the simple upstream pipeline (no webhook, polling only). It builds the project and triggers the existing test job only on success.

`groovy
pipeline {
    agent any

    triggers {
        // Poll GitHub for changes (no webhook required).
        pollSCM('H/5 * * * *')
    }

    stages {
        stage('Checkout') {
            steps {
                echo 'Checking out source code...'
                checkout scm
            }
        }

        stage('Restore') {
            steps {
                echo 'Restoring dependencies...'
                withDotNet(sdk: 'dotnet_10') {
                    bat 'dotnet restore Practice_JK-Allure.csproj'
                }
            }
        }

        stage('Build') {
            steps {
                echo 'Building application...'
                withDotNet(sdk: 'dotnet_10') {
                    bat 'dotnet build Practice_JK-Allure.csproj --configuration Release --no-restore'
                }
            }
        }

        stage('Trigger Test Job') {
            steps {
                echo 'Triggering downstream test job...'
                build job: 'Jenkins-Practice ppl', wait: false
            }
        }
    }

    post {
        failure {
            echo 'Build failed. Test job was not triggered.'
        }
        cleanup {
            deleteDir()
        }
    }
}
`

### 9.4 Downstream Jenkinsfile (existing test/report job)

The downstream job keeps the existing test + Allure + email responsibility. In the simple setup, it can remain as the normal test pipeline (checkout/restore/build/test/report). The important part is that **Build-Application triggers it** after a successful upstream build.

Minimal downstream trigger relationship (inside upstream job):

`groovy
build job: 'Jenkins-Practice ppl', wait: false
`

Notes:
- wait: false means the upstream build finishes after triggering the test job (it does not wait for test completion).
- Because the trigger stage runs after the build stage, a build failure prevents the downstream job from starting.
- The job name must match exactly (Jenkins-Practice ppl).
- If Jenkins uses folders, use the full job path, for example Folder/Jenkins-Practice ppl.

### 9.5 Optional: pass upstream context to downstream

To make the downstream run traceable to the exact upstream build/commit, pass parameters:

Upstream:

`groovy
build job: 'Jenkins-Practice ppl',
    wait: false,
    parameters: [
        string(name: 'GIT_BRANCH', value: env.BRANCH_NAME ?: 'Practice-Branch'),
        string(name: 'GIT_COMMIT', value: env.GIT_COMMIT ?: ''),
        string(name: 'UPSTREAM_BUILD', value: env.BUILD_NUMBER)
    ]
`

Downstream (add parameters and display them):

`groovy
parameters {
    string(name: 'GIT_BRANCH', defaultValue: 'Practice-Branch', description: 'Branch from upstream build job')
    string(name: 'GIT_COMMIT', defaultValue: '', description: 'Commit from upstream build job')
    string(name: 'UPSTREAM_BUILD', defaultValue: '', description: 'Upstream build number')
}
`

This is optional for the simple setup. The simple version works when both jobs read from the same repository/branch configuration.

### 9.6 Notes

- **No webhook:** polling is used (H/5 * * * *). There is a small delay (up to ~5 minutes) after a push.
- **Webhook alternative:** replace pollSCM(...) with githubPush() and configure a GitHub webhook to http://<JENKINS_URL>/github-webhook/ (Jenkins must be publicly reachable).
- **Windows agent:** examples use at, PowerShell, and deleteDir().
- **Do not create a mess:** keep upstream changes on a dedicated branch (e.g. jenkins-build-pipeline) and point only the Build-Application job to that branch/script.

