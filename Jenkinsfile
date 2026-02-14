pipeline {
    agent {
        docker {
            image 'mcr.microsoft.com/dotnet/sdk:8.0'
        }
    }

    stages {
        stage('Build') {
            steps {
                sh 'dotnet restore program00/program00.csproj'
                sh 'dotnet build program00/program00.csproj'
                sh 'dotnet run --project program00'
            }
        }
    }
}
