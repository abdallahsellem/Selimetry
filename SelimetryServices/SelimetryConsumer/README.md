# Selimetry

A comprehensive observability and monitoring platform built with ASP.NET Core 8.0 that collects, aggregates, and analyzes application logs and metrics.

## Overview

Selimetry is a centralized logging and metrics aggregation service designed to provide real-time insights into application health and performance. It accepts logs from multiple services, automatically calculates various metrics, and provides a RESTful API for querying both logs and metrics.

## Features

### Log Management
- **Centralized Log Collection**: Accept logs from multiple services via REST API
- **Flexible Querying**: Filter logs by service name, level, environment, timestamp, and more
- **Exception Tracking**: Dedicated support for exception logging and tracking
- **Metadata Support**: Store additional context as JSON metadata

### Metrics Aggregation
- **Automated Metric Calculation**: Background service that periodically aggregates logs into metrics
- **Multiple Metric Types**:
  - **Request Count**: Total number of requests per service
  - **Error Rate**: Percentage of error-level logs
  - **Exception Rate**: Frequency of exceptions
  - **Activity by Hour**: Hourly activity patterns
  - **Logs Per Minute**: Request throughput metrics
  - **Health Score**: Composite health indicator based on errors and warnings

### Smart Metric Storage
- **Change Detection**: Only stores metrics when values change, reducing database bloat
- **Service-Level Granularity**: Metrics tracked per service and environment
- **Time-Series Data**: Timestamped metrics for trend analysis

## Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: PostgreSQL 16
- **ORM**: Entity Framework Core with Npgsql
- **Containerization**: Docker & Docker Compose
- **API Documentation**: Swagger/OpenAPI
- **Object Mapping**: AutoMapper

## Architecture

### Core Components

#### Models
- **Log**: Represents application log entries with severity levels, timestamps, and metadata
- **Metric**: Stores calculated metrics including CPU usage, memory, request counts, and error rates

#### Controllers
- **LogsController**: Handles log ingestion and retrieval
- **MetricsController**: Provides access to calculated metrics

#### Background Services
- **MetricsAggregatorService**: Runs every 250 seconds to aggregate logs into metrics
- **MetricComparisonService**: Compares new metrics with existing ones to detect changes

#### Metric Calculators
Implements the strategy pattern with `IMetricCalculator` interface:
- `RequestCountCalculator`
- `ErrorRateCalculator`
- `ExceptionRateCalculator`
- `ActivityByHourCalculator`
- `LogsPerMinuteCalculator`
- `HealthScoreCalculator`

## Getting Started

### Prerequisites
- Docker and Docker Compose
- .NET 8.0 SDK (for local development)

### Running with Docker Compose

1. Clone the repository
2. Navigate to the project directory
3. Start the services:

```bash
docker-compose up
```

This will start:
- **Backend API**: Available at `http://localhost:8080`
- **PostgreSQL Database**: Running on port 5432
- **Swagger UI**: Available at `http://localhost:8080/swagger` (in Development mode)

### Database Configuration

The application uses PostgreSQL with the following default credentials:
- **Host**: observability_db
- **Port**: 5432
- **Database**: Selimetry
- **Username**: admin
- **Password**: 123456

> **Note**: These credentials are for development only. Change them for production use.

### Local Development

1. Restore dependencies:
```bash
dotnet restore
```

2. Update the connection string in `appsettings.Development.json` if needed

3. Run database migrations:
```bash
dotnet ef database update
```

4. Run the application:
```bash
dotnet run
```

Or use watch mode for hot reload:
```bash
dotnet watch run
```

## API Endpoints

### Logs

#### Create Logs
```http
POST /api/logs
Content-Type: application/json

[
  {
    "serviceName": "AuthService",
    "level": "Info",
    "message": "User logged in successfully",
    "timestamp": "2024-12-06T12:00:00Z",
    "environment": "Production",
    "exception": null,
    "metadata": {
      "userId": "12345",
      "ip": "192.168.1.1"
    }
  }
]
```

#### Query Logs
```http
GET /api/logs?serviceName=AuthService&level=Error&startDate=2024-12-01&endDate=2024-12-06
```

**Query Parameters**:
- `serviceName`: Filter by service name
- `level`: Filter by log level (Info, Warning, Error)
- `environment`: Filter by environment
- `message`: Search in message text
- `startDate`: Start of date range
- `endDate`: End of date range
- `hasException`: Filter logs with exceptions
- `id`: Get specific log by ID

### Metrics

#### Get Metrics
```http
GET /api/metrics?serviceName=AuthService&metricName=RequestCount&startDate=2024-12-01
```

**Query Parameters**:
- `serviceName`: Filter by service name
- `metricName`: Filter by metric type
- `environment`: Filter by environment
- `startDate`: Start of date range
- `endDate`: End of date range

#### Delete Metrics
```http
DELETE /api/metrics/{id}
```

## Database Schema

### Logs Table
- `Id`: Primary key
- `ServiceName`: Name of the service (max 100 chars)
- `Level`: Log level (max 20 chars)
- `Message`: Log message (max 5000 chars)
- `Timestamp`: When the log occurred
- `Environment`: Deployment environment (max 50 chars)
- `Exception`: Exception details (nullable)
- `MetadataJson`: Additional metadata as JSON (nullable)

### Metrics Table
- `Id`: Primary key
- `ServiceName`: Name of the service (max 100 chars)
- `MetricName`: Type of metric (max 100 chars)
- `Timestamp`: When the metric was calculated
- `CpuUsage`: CPU usage percentage (0-100)
- `MemoryUsage`: Memory usage in bytes
- `RequestCount`: Number of requests
- `AverageResponseTime`: Average response time
- `ErrorCount`: Number of errors
- `Environment`: Deployment environment (max 50 chars)

## Metrics Aggregation

The `MetricsAggregatorService` background service:
- Runs every **250 seconds**
- Analyzes logs from the last **5 minutes**
- Calculates metrics using all registered calculators
- Only saves metrics that have changed since the last calculation
- Provides detailed console logging for monitoring

## Configuration

### Application Settings

Edit `appsettings.json` or `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=Selimetry;Username=admin;Password=123456"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Docker Configuration

The `docker-compose.yml` file configures:
- Hot reload with `dotnet watch`
- Volume mounting for NuGet packages
- Network isolation
- Persistent PostgreSQL storage

## Development

### Project Structure
```
Selimetry/
├── Controllers/          # API endpoints
├── DBContext/           # Entity Framework context
├── DTO/                 # Data Transfer Objects
├── Mappings/            # AutoMapper profiles
├── Migrations/          # EF Core migrations
├── Models/              # Domain models
├── Repositories/        # Data access layer
├── Services/
│   ├── BackGroundServices/    # Background tasks
│   └── MetricsCalculators/    # Metric calculation logic
├── Dockerfile           # Container configuration
├── Program.cs           # Application entry point
└── Selimetry.csproj     # Project file
```

### Adding New Metric Calculators

1. Create a new class implementing `IMetricCalculator`
2. Implement `CalculateMetricsAsync` method
3. Define `MetricCategory` property
4. Register in `MetricsAggregatorService` constructor

Example:
```csharp
public class CustomCalculator : IMetricCalculator
{
    public string MetricCategory => "CustomMetric";

    public Task<List<Metric>> CalculateMetricsAsync(List<Log> logs, DateTime timestamp)
    {
        // Your calculation logic
        return Task.FromResult(metrics);
    }
}
```

## Monitoring

The application provides extensive console logging:
- Service startup/shutdown events
- Aggregation job execution times
- Number of logs processed
- Metrics calculated and saved
- Error details for troubleshooting

## Docker Support

### Development Dockerfile
- Based on `mcr.microsoft.com/dotnet/sdk:8.0`
- Includes `dotnet-ef` tools
- Configured for hot reload
- Exposes port 8080

### Docker Compose Services
- **backend**: ASP.NET Core application
- **db**: PostgreSQL database with persistent volume

## License

This project is proprietary software.

## Contributing

This is a private project. For contribution guidelines, please contact the project maintainer.
