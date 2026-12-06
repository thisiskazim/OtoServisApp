FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /app

COPY global.json nuget.config ./
COPY src/ ./src/

RUN dotnet restore src/OtoServis.Api/OtoServis.Api.csproj \
    --configfile nuget.config

EXPOSE 8080

CMD ["dotnet", "run", "--project", "src/OtoServis.Api", "--no-restore", "--no-launch-profile"]
