# Imagen de runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Imagen de build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Restaurar dependencias (asumiendo contexto en la raíz de la solución)
COPY ["Inventory.WebAPI/Inventory.WebAPI.csproj", "Inventory.WebAPI/"]
COPY ["Inventory.Application/Inventory.Application.csproj", "Inventory.Application/"]
COPY ["Inventory.Infrastructure/Inventory.Infrastructure.csproj", "Inventory.Infrastructure/"]
COPY ["Inventory.Domain/Inventory.Domain.csproj", "Inventory.Domain/"]
RUN dotnet restore "Inventory.WebAPI/Inventory.WebAPI.csproj"

# Copiar el resto del código
COPY . .
WORKDIR "/src/Inventory.WebAPI"
RUN dotnet build "Inventory.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Inventory.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Inventory.WebAPI.dll"]