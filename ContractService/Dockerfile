FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["contract-api/contract-api.csproj", "contract-api/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Infra.Data/Infra.Data.csproj", "Infra.Data/"]
COPY ["Infra.RabbitMqConsumer/Infra.RabbitMqConsumer.csproj", "Infra.RabbitMqConsumer/"]

RUN dotnet restore "contract-api/contract-api.csproj"

COPY . .
WORKDIR "/src/contract-api"
RUN dotnet build "contract-api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "contract-api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "contract-api.dll"]
