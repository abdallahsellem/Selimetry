# Development Dockerfile for ASP.NET 8.0
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS development

# Set working directory
WORKDIR /app

# Install dotnet-ef and other tools (optional)
RUN dotnet tool install --global dotnet-ef --version 8.0.0
ENV PATH="${PATH}:/root/.dotnet/tools"

# Expose ports
EXPOSE 8080

# Set environment variables for development
ENV ASPNETCORE_ENVIRONMENT=Development
ENV DOTNET_USE_POLLING_FILE_WATCHER=true
ENV DOTNET_WATCH_RESTART_ON_RUDE_EDIT=true

# Copy project files
COPY ["Selimetry/Selimetry.csproj", "Selimetry/"]

# Restore dependencies
RUN dotnet restore "Selimetry/Selimetry.csproj"

# Copy all source code
COPY . .

# Set working directory to project
WORKDIR /app/Selimetry

# RUN dotnet ef database update

