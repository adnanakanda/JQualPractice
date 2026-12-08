
pipeline {
    agent any

    parameters {
        choice(
            name: 'BROWSER',
            choices: ['Chrome', 'Firefox', 'Edge'],
            description: 'Select the browser for test execution'
        )

        choice(
            name: 'TEST_CATEGORY',
            choices: ['ALL', 'UI', 'API'],
            description: 'Select which category of tests to execute'
        )

        choice(
            name: 'TEST_ENVIRONMENT',
            choices: ['QA', 'Staging', 'Production'],
            description: 'Select the target environment'
        )

        booleanParam(
            name: 'HEADLESS',
            defaultValue: true,
            description: 'Run browser tests in headless mode'
        )
    }

    triggers {
        cron('H 9 * * 1-5')
    }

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

                    bat "\"${allureHome}\\bin\\allure.bat\" --version"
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

                bat '''
                    if exist allure-results (
                        rmdir /s /q allure-results
                    )
                '''
            }
        }

        stage('Run Automated Tests') {
            steps {
                echo 'Executing NUnit automated tests...'

                withDotNet(sdk: 'dotnet_10') {
                    script {
                        def testExitCode = bat(
                            script: '''
                                dotnet test Practice_JK-Allure.csproj --no-build --logger "console;verbosity=normal"
                            ''',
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

                bat '''
                    if not exist allure-results (
                        echo ERROR: Allure results directory was not generated.
                        exit /b 1
                    )

                    dir allure-results
                '''
            }
        }

        stage('Pipeline Complete') {
            steps {
                echo 'Automation pipeline execution completed!'
            }
        }
    }

    post {
        always {
            script {
                if (fileExists('allure-results')) {

                    // 1. Generate and publish Allure report
                    echo 'Publishing Allure report...'

                    allure(
                        includeProperties: false,
                        jdk: '',
                        results: [[path: 'allure-results']]
                    )

                    // 2. Compress Allure results
                    echo 'Creating Allure results ZIP...'

                    bat '''
                        powershell -NoProfile -ExecutionPolicy Bypass -Command "Compress-Archive -Path 'allure-results\\*' -DestinationPath 'allure-results.zip' -Force"
                    '''

                    // 3. Archive ZIP in Jenkins
                    echo 'Archiving Allure results...'

                    archiveArtifacts(
                        artifacts: 'allure-results.zip',
                        fingerprint: true
                    )

                    // 4. Send email with ZIP attachment and build link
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
