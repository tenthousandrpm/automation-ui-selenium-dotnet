FROM mcr.microsoft.com/dotnet/sdk:8.0

# `make test` runs this container as the host user, who has no home directory here.
ENV HOME=/tmp/home DOTNET_CLI_HOME=/tmp/home NUGET_PACKAGES=/nuget

WORKDIR /app
COPY src/ ./src/

# Any user must be able to build the project and read the packages.
RUN mkdir -p /tmp/home \
    && dotnet restore src/AutomationUISelenium/AutomationUISelenium.csproj \
    && chmod -R a+rwX /app /nuget /tmp/home

ENTRYPOINT ["dotnet", "test", "src/AutomationUISelenium/AutomationUISelenium.csproj", "--no-restore", "-v", "normal", "--logger", "trx;LogFileName=results.trx", "--results-directory", "/app/reports"]
