FROM mcr.microsoft.com/playwright/dotnet:v1.61.0-noble

WORKDIR /src

COPY PlaywrightDemo/*.csproj ./PlaywrightDemo/
RUN dotnet restore ./PlaywrightDemo/PlaywrightDemo.csproj

COPY PlaywrightDemo/. ./PlaywrightDemo/
WORKDIR /src/PlaywrightDemo
RUN dotnet build -c Release

ENTRYPOINT ["dotnet", "test", "-c", "Release", "--logger", "trx;LogFileName=test-results.trx", "--results-directory", "/src/PlaywrightDemo/TestResults"]
