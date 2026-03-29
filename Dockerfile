FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /app
COPY src/ ./src/

RUN dotnet restore src/AutomationUISelenium/AutomationUISelenium.csproj

ENTRYPOINT ["dotnet", "test", "src/AutomationUISelenium/AutomationUISelenium.csproj", "--no-restore", "-v", "normal", "--logger", "trx;LogFileName=results.trx", "--results-directory", "/app/reports"]
