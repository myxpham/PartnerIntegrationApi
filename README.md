# Partner Integration BFF

A .NET 8 Backend-for-Frontend (BFF) service that receives partner transactions, validates requests, verifies partners through an external API, and publishes transactions to RabbitMQ for downstream processing.

---

## Features

### Transaction Endpoint

POST `/api/v1/partner/transactions`

Accepts partner transaction requests:

```json
{
  "partnerId": "P-1001",
  "transactionReference": "TXN-99823",
  "amount": 250.00,
  "currency": "USD",
  "timestamp": "2024-05-10T14:30:00Z"
}
```

### Validation

Implemented using FluentValidation.

Validation rules:

- PartnerId is required
- TransactionReference is required
- Amount must be greater than 0
- Currency must be supported
- Timestamp is required

### Partner Verification

Before accepting a transaction, the service validates the partner through a mock Partner Verification API.

The mock endpoint randomly:

- Returns success 70% of the time
- Simulates timeout 30% of the time

### Resilience

Implemented using .NET 8 HttpClient Resilience Pipeline (Polly).

Strategies:

- Retry
- Exponential backoff
- Timeout handling

### Messaging

Valid transactions are published to RabbitMQ.

### Authentication

Supports:

- JWT Bearer Token
- API Key (`X-Api-Key`)

If a valid API Key is supplied, JWT validation is bypassed.

### Global Exception Handling

Centralized exception handling using `IExceptionHandler`.

### Testing

Unit tests cover:

- Validation logic
- Transaction processing
- Partner verification flow

---

# Solution Structure

```text
src
├── Api
├── Application
├── Domain
└── Infrastructure

tests
└── PartnerIntegration.Tests
```

### Domain

Contains business entities and contracts.

### Application

Contains:

- Use cases
- Validators
- Interfaces
- Exceptions

### Infrastructure

Contains:

- RabbitMQ implementation
- Partner verification integration
- External services

### Api

Contains:

- Controllers
- Authentication
- Middleware
- Dependency Injection

---

# Architecture

Request Flow

Client
  |
  v
Partner Transaction API
  |
  +--> FluentValidation
  |
  +--> Partner Verification API
  |       |
  |       +--> Retry + Timeout
  |
  +--> RabbitMQ
  |
  v
Accepted Response
