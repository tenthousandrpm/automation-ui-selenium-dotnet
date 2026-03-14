FROM mcr.microsoft.com/dotnet/sdk:8.0

# Install .NET 10 SDK (required by the C# VS Code extension language server)
RUN apt-get update && apt-get install -y wget && \
    wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh && \
    chmod +x dotnet-install.sh && \
    ./dotnet-install.sh --channel 10.0 && \
    rm dotnet-install.sh
ENV PATH="$PATH:/root/.dotnet"

WORKDIR /app
COPY src/ ./src/

RUN dotnet restore src/AutomationUISelenium/AutomationUISelenium.csproj

ENTRYPOINT ["dotnet", "test", "src/AutomationUISelenium/AutomationUISelenium.csproj", "--no-restore", "-v", "normal"]
