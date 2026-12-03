
pipeline {
    agent any

    stages {
        stage('Welcome') {
            steps {
                echo 'Welcome to my first Jenkins pipeline!'
                echo 'Starting Jenkins execution...'
            }
        }

        stage('Check Environment') {
            steps {
                echo 'Checking build environment'
                bat 'whoami'
                bat 'dotnet --version'
                bat 'git --version'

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
                bat 'dotnet restore Practice_JK-Allure.csproj'
            }
        }

        stage('Build Project') {
            steps {
                echo 'Building the automation project...'
                bat 'dotnet build Practice_JK-Allure.csproj --no-restore'
            }
        }

        stage('Clean Previous Allure Results') {
            steps {
                echo 'Cleaning previous Allure results...'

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

                script {
                    def testExitCode = bat(
                        script: 'dotnet test Practice_JK-Allure.csproj --no-build --logger "console;verbosity=normal"',
                        returnStatus: true
                    )

                    if (testExitCode != 0) {
                        unstable("Tests reported failures (exit code ${testExitCode}). See the Allure report.")
                    }
                }
            }
        }

        stage('Verify Allure Results') {
            steps {
                echo 'Checking generated Allure results...'

                bat '''
                    if not exist allure-results (
                        echo ERROR: Allure results directory was not generated.
                        exit /b 1
                    )

                    dir allure-results
                '''
            }
        }

        stage('Pipeline Complete !') {
            steps {
                echo 'Basic Jenkins pipeline completed successfully!'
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
    }
}
