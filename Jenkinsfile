
pipeline {
    agent any

    stages {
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
                echo 'Automation pipeline completed successfully!'
            }
        }
    }

    post {
        always {
            script {
                if (fileExists('allure-results')) {
                    echo 'Publishing Allure report...'

                    allure(
                        includeProperties: false,
                        jdk: '',
                        results: [[path: 'allure-results']]
                    )
                } else {
                    echo 'Allure results directory not found. Skipping report publication.'
                }
            }
        }

        cleanup {
            echo 'Cleaning Jenkins workspace...'
            deleteDir()
        }
    }
}
