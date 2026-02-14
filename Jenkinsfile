pipeline {
    agent {
        docker {
            image 'mcr.microsoft.com/dotnet/sdk:8.0'
            args '-u root'
        }
    }

    stages {
        stage('Restore') {
            steps {
                sh 'dotnet restore workspace.sln'
            }
        }

        stage('Build') {
            steps {
                sh 'dotnet build workspace.sln --configuration Release'
            }
        }

        stage('Run Program') {
            steps {
                sh 'dotnet run --project program00'
            }
        }
    }
}
