FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["InventoryManagementSystem.ConsoleApp/InventoryManagementSystem.ConsoleApp.csproj", "InventoryManagementSystem.ConsoleApp/"]
RUN dotnet restore "InventoryManagementSystem.ConsoleApp/InventoryManagementSystem.ConsoleApp.csproj"
COPY . .
WORKDIR "/src/InventoryManagementSystem.ConsoleApp"
RUN dotnet build "./InventoryManagementSystem.ConsoleApp.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./InventoryManagementSystem.ConsoleApp.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InventoryManagementSystem.ConsoleApp.dll"]
