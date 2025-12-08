pipeline {
    agent any
    
    options {
        // Keep last 10 builds
        buildDiscarder(logRotator(numToKeepStr: '10'))
        // Timeout after 30 minutes
        timeout(time: 30, unit: 'MINUTES')
        // Add timestamps to console output
        timestamps()
    }
    
    environment {
        // Docker configuration
        DOCKER_IMAGE_NAME = "shopping-mart-tests"
        DOCKER_REGISTRY = "docker.io"
        GIT_REPO_URL = "${GIT_URL}"
        
        // Test configuration
        BASE_URL = "http://host.docker.internal:5173"
        API_BASE_URL = "http://host.docker.internal:5000"
        HEADLESS = "true"
        
        // Email configuration
        RECIPIENT_EMAIL = "${GIT_COMMITTER_EMAIL}"
        JENKINS_EMAIL = "jenkins@yourdomain.com"
    }
    
    stages {
        stage('Checkout') {
            steps {
                echo "========== Checking out code from GitHub =========="
                checkout scm
                echo "Repository: ${GIT_REPO_URL}"
                echo "Branch: ${GIT_BRANCH}"
                echo "Commit: ${GIT_COMMIT}"
            }
        }
        
        stage('Build Docker Image') {
            steps {
                echo "========== Building Docker image for tests =========="
                dir('tests') {
                    script {
                        try {
                            sh '''
                                docker build -t ${DOCKER_IMAGE_NAME}:${BUILD_NUMBER} .
                                docker tag ${DOCKER_IMAGE_NAME}:${BUILD_NUMBER} ${DOCKER_IMAGE_NAME}:latest
                                echo "Docker image built: ${DOCKER_IMAGE_NAME}:${BUILD_NUMBER}"
                            '''
                        } catch (Exception e) {
                            echo "Failed to build Docker image: ${e.message}"
                            currentBuild.result = 'FAILURE'
                            throw e
                        }
                    }
                }
            }
        }
        
        stage('Run Tests') {
            steps {
                echo "========== Running Selenium tests =========="
                script {
                    try {
                        sh '''
                            mkdir -p reports
                            docker run --rm \
                                --network host \
                                -v ${WORKSPACE}/reports:/app/reports \
                                -e BASE_URL=${BASE_URL} \
                                -e API_BASE_URL=${API_BASE_URL} \
                                -e HEADLESS=${HEADLESS} \
                                ${DOCKER_IMAGE_NAME}:${BUILD_NUMBER}
                        '''
                    } catch (Exception e) {
                        echo "Tests failed with error: ${e.message}"
                        currentBuild.result = 'FAILURE'
                    }
                }
            }
        }
        
        stage('Generate Report') {
            steps {
                echo "========== Generating test report =========="
                script {
                    try {
                        // Check if test report exists
                        sh '''
                            if [ -f reports/test_report.html ]; then
                                echo "Test report generated successfully"
                                ls -lh reports/test_report.html
                            else
                                echo "Warning: Test report not found"
                            fi
                        '''
                        
                        // Publish HTML report
                        publishHTML([
                            reportDir: 'reports',
                            reportFiles: 'test_report.html',
                            reportName: 'Selenium Test Report',
                            keepAll: true,
                            alwaysLinkToLastBuild: true,
                            allowMissing: false
                        ])
                    } catch (Exception e) {
                        echo "Failed to publish report: ${e.message}"
                    }
                }
            }
        }
        
        stage('Archive Results') {
            steps {
                echo "========== Archiving test artifacts =========="
                script {
                    try {
                        archiveArtifacts artifacts: 'reports/**/*', 
                                        allowEmptyArchive: true
                    } catch (Exception e) {
                        echo "Failed to archive artifacts: ${e.message}"
                    }
                }
            }
        }
    }
    
    post {
        always {
            echo "========== Cleaning up Docker resources =========="
            sh '''
                docker rmi ${DOCKER_IMAGE_NAME}:${BUILD_NUMBER} || true
                docker image prune -f || true
            '''
        }
        
        success {
            echo "========== Build Successful =========="
            script {
                def testSummary = """
                ✅ TESTS PASSED
                
                Build Details:
                - Build Number: ${BUILD_NUMBER}
                - Build URL: ${BUILD_URL}
                - Repository: ${GIT_REPO_URL}
                - Branch: ${GIT_BRANCH}
                - Commit: ${GIT_COMMIT}
                
                Test Report: ${BUILD_URL}Selenium_Test_Report/
                
                Jenkins Automation Server
                """
                
                emailext(
                    subject: "✅ [PASS] Shopping Mart - Selenium Tests #${BUILD_NUMBER}",
                    body: testSummary,
                    to: "${RECIPIENT_EMAIL}",
                    from: "${JENKINS_EMAIL}",
                    mimeType: 'text/plain',
                    attachmentsPattern: 'reports/**/*.html'
                )
            }
        }
        
        failure {
            echo "========== Build Failed =========="
            script {
                def testSummary = """
                ❌ TESTS FAILED
                
                Build Details:
                - Build Number: ${BUILD_NUMBER}
                - Build URL: ${BUILD_URL}
                - Repository: ${GIT_REPO_URL}
                - Branch: ${GIT_BRANCH}
                - Commit: ${GIT_COMMIT}
                
                Error Details:
                ${currentBuild.description ?: 'See logs for details'}
                
                Build Log: ${BUILD_URL}console
                
                Please review the test failures and fix them before pushing again.
                
                Jenkins Automation Server
                """
                
                emailext(
                    subject: "❌ [FAIL] Shopping Mart - Selenium Tests #${BUILD_NUMBER}",
                    body: testSummary,
                    to: "${RECIPIENT_EMAIL}",
                    from: "${JENKINS_EMAIL}",
                    mimeType: 'text/plain',
                    attachmentsPattern: 'reports/**/*.html'
                )
            }
        }
        
        unstable {
            echo "========== Build Unstable =========="
        }
        
        cleanup {
            echo "========== Pipeline cleanup =========="
            deleteDir()
        }
    }
}
