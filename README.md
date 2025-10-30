# Mutual Fund Order Management System - Bulk Head Pattern

A distributed mutual fund order management system for broker dealers implementing the bulk head pattern for fault isolation and resource management.

## Architecture Overview

This system implements the **Bulk Head Pattern** to isolate different service domains and prevent cascading failures. Each service operates independently with dedicated resources and thread pools.

### Service Architecture

```
┌─────────────────────┐    ┌─────────────────────┐    ┌─────────────────────┐
│ Order Processing    │    │ Portfolio Mgmt      │    │ Compliance Service  │
│ Service             │    │ Service             │    │                     │
│ Port: 5001          │    │ Port: 5002          │    │ Port: 5003          │
│ Max Concurrency: 20│    │ Max Concurrency: 15│    │ Max Concurrency: 10│
└─────────────────────┘    └─────────────────────┘    └─────────────────────┘

┌─────────────────────┐    ┌─────────────────────┐
│ Settlement Service  │    │ Notification Service│
│                     │    │                     │
│ Port: 5004          │    │ Port: 5005          │
│ Max Concurrency: 8 │    │ Max Concurrency: 25│
└─────────────────────┘    └─────────────────────┘
```

## Bulk Head Pattern Implementation

### Resource Isolation
- **Dedicated Thread Pools**: Each service has its own thread pool with configurable concurrency limits
- **Port Isolation**: Services run on separate ports to prevent interference
- **Memory Isolation**: Independent memory spaces and resource allocation
- **Circuit Breakers**: Prevent cascading failures across services

### Service Domains

#### 1. Order Processing Service (Port 5001)
- **Purpose**: Handle buy/sell orders with validation
- **Concurrency**: 20 concurrent operations
- **Features**: Order creation, validation, status updates, cancellation
- **Endpoints**:
  - `POST /api/orders` - Create new order
  - `GET /api/orders/{id}` - Get order by ID
  - `GET /api/orders/client/{clientId}` - Get client orders
  - `PUT /api/orders/{id}/status` - Update order status
  - `DELETE /api/orders/{id}` - Cancel order

#### 2. Portfolio Management Service (Port 5002)
- **Purpose**: Track holdings and positions
- **Concurrency**: 15 concurrent operations
- **Features**: Portfolio tracking, holding updates, trade processing
- **Endpoints**:
  - `GET /api/portfolio/{clientId}` - Get client portfolio
  - `GET /api/portfolio/{clientId}/holdings` - Get holdings
  - `GET /api/portfolio/{clientId}/value` - Get portfolio value
  - `PUT /api/portfolio/{clientId}/holdings/{fundSymbol}` - Update holding
  - `POST /api/portfolio/{clientId}/trades` - Process trade

#### 3. Compliance Service (Port 5003)
- **Purpose**: Regulatory checks and compliance validation
- **Concurrency**: 10 concurrent operations
- **Features**: Compliance validation, regulatory checks, audit trails

#### 4. Settlement Service (Port 5004)
- **Purpose**: Trade settlement and clearing operations
- **Concurrency**: 8 concurrent operations
- **Features**: Settlement processing, clearing house integration

#### 5. Notification Service (Port 5005)
- **Purpose**: Alerts and status updates
- **Concurrency**: 25 concurrent operations
- **Features**: Email, SMS, push notifications, event broadcasting

## Fault Tolerance Features

### Circuit Breaker Pattern
- **Failure Threshold**: 5 failures before opening circuit
- **Timeout**: 1-2 minutes before attempting reset
- **Half-Open State**: Gradual recovery testing

### Retry Policies
- **Exponential Backoff**: 2^attempt seconds delay
- **Max Retries**: 3 attempts
- **Transient Error Handling**: HTTP timeouts, network issues

### Resource Management
- **Semaphore Limits**: Control concurrent operations
- **Task Scheduler**: Custom scheduler for resource isolation
- **Memory Management**: Dedicated resource pools per service

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio Code with C# Dev Kit
- Windows/Linux/macOS

### Building the Solution

```bash
# Clone the repository
cd "bulk head"

# Restore dependencies
dotnet restore

# Build all projects
dotnet build

# Run individual services
dotnet run --project src/Services/OrderProcessingService
dotnet run --project src/Services/PortfolioManagementService
dotnet run --project src/Services/ComplianceService
dotnet run --project src/Services/SettlementService
dotnet run --project src/Services/NotificationService
```

### Testing the APIs

Each service includes Swagger UI for testing:

- Order Processing: http://localhost:5001/swagger
- Portfolio Management: http://localhost:5002/swagger
- Compliance: http://localhost:5003/swagger
- Settlement: http://localhost:5004/swagger
- Notification: http://localhost:5005/swagger

## Configuration

### Bulk Head Settings
Configure concurrency limits in `Constants.BulkHeadSettings`:

```csharp
public static class BulkHeadSettings
{
    public const int OrderProcessingMaxConcurrency = 20;
    public const int PortfolioManagementMaxConcurrency = 15;
    public const int ComplianceMaxConcurrency = 10;
    public const int SettlementMaxConcurrency = 8;
    public const int NotificationMaxConcurrency = 25;
}
```

### Service Ports
Modify ports in `Constants.ServicePorts`:

```csharp
public static class ServicePorts
{
    public const int OrderProcessing = 5001;
    public const int PortfolioManagement = 5002;
    public const int Compliance = 5003;
    public const int Settlement = 5004;
    public const int Notification = 5005;
}
```

## Development Guidelines

### Adding New Services
1. Create new Web API project in `src/Services/`
2. Add project reference to `MutualFundOrderManagement.Common`
3. Implement `BulkHeadExecutor` with appropriate concurrency limits
4. Add service-specific business logic
5. Update solution file and constants

### Extending Functionality
- **Models**: Add new models in `Common/Models/`
- **Infrastructure**: Extend patterns in `Common/Infrastructure/`
- **Services**: Implement business logic with bulk head isolation
- **APIs**: Follow RESTful conventions and error handling

### Best Practices
- Use dependency injection for service isolation
- Implement comprehensive logging and monitoring
- Follow async/await patterns throughout
- Include proper exception handling and retry policies
- Maintain separate data stores when possible

## Monitoring and Observability

### Logging
- Console logging enabled for all services
- Debug logging in development environment
- Structured logging with correlation IDs

### Health Checks
- Individual service health endpoints
- Circuit breaker status monitoring
- Resource utilization tracking

## Production Considerations

### Deployment
- Container orchestration (Docker/Kubernetes)
- Load balancing across service instances
- Service mesh for inter-service communication
- Database per service pattern

### Scaling
- Horizontal scaling per service
- Independent deployment pipelines
- Circuit breaker coordination
- Resource pool management

## License

This project is for educational and demonstration purposes, showcasing the bulk head pattern implementation in a financial services context.