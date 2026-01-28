FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["proposal-api/proposal-api.csproj", "proposal-api/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Infra.Data/Infra.Data.csproj", "Infra.Data/"]
COPY ["Infra.RabbitMqProducer/Infra.RabbitMqProducer.csproj", "Infra.RabbitMqProducer/"]

RUN dotnet restore "proposal-api/proposal-api.csproj"

COPY . .
WORKDIR "/src/proposal-api"
RUN dotnet build "proposal-api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "proposal-api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "proposal-api.dll"]
