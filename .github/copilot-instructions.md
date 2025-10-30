<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

## Mutual Fund Order Management System - Bulk Head Pattern

This project implements a distributed mutual fund order management system for broker dealers using the bulk head pattern for fault isolation and resource management.

### Architecture Principles
- **Bulk Head Pattern**: Isolate different services to prevent cascading failures
- **Fault Tolerance**: Each service operates independently with proper error handling
- **Resource Isolation**: Separate thread pools and resources for each service domain
- **Async Processing**: Non-blocking operations for better throughput

### Service Domains
- **Order Processing Service**: Handle buy/sell orders with validation
- **Portfolio Management Service**: Track holdings and positions
- **Compliance Service**: Regulatory checks and compliance validation
- **Settlement Service**: Trade settlement and clearing operations
- **Notification Service**: Alerts and status updates

### Development Guidelines
- Use dependency injection for service isolation
- Implement circuit breaker patterns for external dependencies
- Use separate data stores for each service when possible
- Follow async/await patterns throughout
- Include comprehensive logging and monitoring
- Implement proper exception handling and retry policies