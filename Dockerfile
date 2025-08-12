# Multi-stage build for RetoSeguridadConsole
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env

# Set working directory
WORKDIR /app

# Copy project files
COPY ["src/RetoSeguridadConsole/RetoSeguridadConsole.csproj", "src/RetoSeguridadConsole/"]
COPY ["tests/RetoSeguridadConsole.Tests/RetoSeguridadConsole.Tests.csproj", "tests/RetoSeguridadConsole.Tests/"]

# Restore dependencies
RUN dotnet restore "src/RetoSeguridadConsole/RetoSeguridadConsole.csproj"
RUN dotnet restore "tests/RetoSeguridadConsole.Tests/RetoSeguridadConsole.Tests.csproj"

# Copy source code
COPY . .

# Build the application
RUN dotnet build "src/RetoSeguridadConsole/RetoSeguridadConsole.csproj" -c Release -o /app/build

# Publish the application
RUN dotnet publish "src/RetoSeguridadConsole/RetoSeguridadConsole.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Set working directory
WORKDIR /app

# Copy published application
COPY --from=build-env /app/publish .

# Expose port for the API
EXPOSE 5000

# Set environment variables for the application
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

# Set default values for encryption (these should be overridden in production)
ENV ENCRYPTION_KEY=DefaultKey123456789012345678901234
ENV ENCRYPTION_IV=DefaultIV1234567890

# Set MongoDB connection (this should be overridden in production)
ENV mongoConn=mongodb://localhost:27017
ENV dbName=retodb

# Health check
HEALTHCHECK --interval=30s --timeout=3s --retries=3 \
    CMD curl -f http://localhost:5000/health || exit 1

# Run the application
ENTRYPOINT ["dotnet", "RetoSeguridadConsole.dll"]
