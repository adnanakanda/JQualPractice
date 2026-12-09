# Jenkins Dual Job (.NET + Allure) - Simple Setup

## 1. Purpose

Simple 2-job Jenkins setup for a .NET NUnit project with Allure:

- **Job 1 (Test job)**: restore/build, run tests, archive `allure-results`, trigger report job.
- **Job 2 (Report job)**: copy archived `allure-results` from Job 1 and publish Allure report.

This keeps test execution and report generation separate.

---

## 2. Flow

1. **Allure-Test** (Job 1) runs.
2. It restores and builds the .NET project.
3. It runs `dotnet test` (test failures mark build as `UNSTABLE`, so post steps still run).
4. It archives `allure-results/**`.
5. It triggers **Allure-Report** (Job 2).
6. **Allure-Report** copies artifacts from the upstream build and publishes the Allure report.

---

## 3. Repository files

- `Jenkinsfile.test` - upstream test job pipeline
- `Jenkinsfile.report` - downstream report job pipeline

---

## 4. Job 1 Pipeline (`Jenkinsfile.test`)

```groovy
pipeline {
    agent any

    stages {
        stage('Restore & Build') {
            steps {
                withDotNet(sdk: 'dotnet_10') {
                    bat 'dotnet restore Practice_JK-Allure.csproj'
                    bat 'dotnet build Practice_JK-Allure.csproj -c Release --no-restore'
                }
            }
        }

        stage('Run Tests') {
            steps {
                script {
                    def testExitCode = bat(
                        script: 'dotnet test Practice_JK-Allure.csproj -c Release --no-build --logger "console;verbosity=normal"',
                        returnStatus: true
                    )
                    if (testExitCode != 0) {
                        unstable("Tests failed. Exit code: ${testExitCode}")
                    }
                }
            }
        }
    }

    post {
        always {
            archiveArtifacts artifacts: 'allure-results/**', allowEmptyArchive: true
            build job: 'Allure-Report', wait: false, propagate: false
        }
    }
}
```

---

## 5. Job 2 Pipeline (`Jenkinsfile.report`)

```groovy
pipeline {
    agent any

    stages {
        stage('Copy Test Results') {
            steps {
                copyArtifacts(
                    projectName: 'Allure-Test',
                    selector: upstream(),
                    filter: 'allure-results/**'
                )
            }
        }

        stage('Verify Results') {
            steps {
                bat 'dir allure-results'
            }
        }
    }

    post {
        always {
            allure(
                includeProperties: false,
                jdk: '',
                results: [[path: 'allure-results']]
            )

            echo 'Allure report generated.'
        }
    }
}
```

---

## 6. Jenkins configuration

### Job 1 - Test job

- **Job name:** `Allure-Test` (must match `projectName` in `Jenkinsfile.report`)
- **Type:** Pipeline
- **Definition:** Pipeline script from SCM
  - **SCM:** Git
  - **Repository URL:** `https://github.com/adnanakanda/JQualPractice.git`
  - **Branch Specifier:** `*/Dual-Job` (or your target branch)
  - **Script Path:** `Jenkinsfile.test`
- **Trigger:** your choice (manual, Poll SCM, etc.)
- **Required:** .NET SDK tool configured in Jenkins as `dotnet_10`

### Job 2 - Report job

- **Job name:** `Allure-Report` (must match `build job:` in `Jenkinsfile.test`)
- **Type:** Pipeline
- **Definition:** Pipeline script from SCM
  - **SCM:** Git
  - **Repository URL:** `https://github.com/adnanakanda/JQualPractice.git`
  - **Branch Specifier:** `*/Dual-Job` (or your target branch)
  - **Script Path:** `Jenkinsfile.report`
- **Trigger:** none needed (triggered by Job 1)
- **Required plugins/tools:**
  - Copy Artifact plugin
  - Allure Jenkins plugin
  - Allure commandline tool configured in Jenkins Global Tool Configuration

---

## 7. Important notes

- Job names must match exactly:
  - `Jenkinsfile.test` -> `build job: 'Allure-Report'`
  - `Jenkinsfile.report` -> `projectName: 'Allure-Test'`
- If jobs are inside folders, use full Jenkins job path (e.g. `Folder/Allure-Report`).
- `returnStatus: true` is used so test failures do not stop the post block; the build becomes `UNSTABLE` and results are still archived.
- `allowEmptyArchive: true` prevents artifact archiving from failing when no results exist.
- `allure-results/**` path must match where your tests write results (`allureConfig.json` controls this in the project).
- If you want cleanup, add `deleteDir()` in `post { cleanup { ... } }` (optional).
