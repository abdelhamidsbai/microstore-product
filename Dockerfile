# Multi-stage build for production-ready image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["MicroStore.Product.sln", "./"]
COPY ["MicroStore.Product.Api/MicroStore.Product.Api.csproj", "MicroStore.Product.Api/"]
COPY ["MicroStore.Product.Domain/MicroStore.Product.Domain.csproj", "MicroStore.Product.Domain/"]
COPY ["MicroStore.Product.Infrastructure/MicroStore.Product.Infrastructure.csproj", "MicroStore.Product.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "MicroStore.Product.sln"

# Copy source code
COPY . .

# Build and publish
WORKDIR "/src/MicroStore.Product.Api"
RUN dotnet publish "MicroStore.Product.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Create data directory for SQLite with proper permissions
RUN mkdir -p /app/data && chmod 777 /app/data

EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "MicroStore.Product.Api.dll"]
