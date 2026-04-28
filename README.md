# Enterprise Architecture with Angular, Web API, MSSQL, CQRS and RabbitMQ

This repository is a downloadable companion project for the article:

**Enterprise Architecture with Angular, Web API, MSSQL, CQRS and RabbitMQ**

It demonstrates a clean enterprise baseline using:

- Angular frontend
- ASP.NET Core Web API
- MSSQL
- CQRS with MediatR
- DDD-style domain model
- RabbitMQ integration
- Transactional Outbox pattern
- Background worker for publishing integration events
- xUnit tests with Moq and FluentAssertions

## Solution structure

```text
/src
 ├── Api                ASP.NET Core Web API
 ├── Application        CQRS commands and queries
 ├── Domain             DDD domain model
 ├── Infrastructure     EF Core, SQL Server, RabbitMQ, Outbox
 ├── Worker             Outbox background processor
 ├── Contracts          Shared DTOs and integration contracts
 └── AngularApp         Angular frontend skeleton

/tests
 └── Application.Tests  Unit/integration-style tests

/docker
 └── docker-compose.yml MSSQL + RabbitMQ
```

## Requirements

- .NET 8 SDK or newer
- Docker Desktop
- Node.js 20+ and Angular CLI if you want to run the frontend

## Start infrastructure

From repository root:

```bash
docker compose -f docker/docker-compose.yml up -d
```

RabbitMQ Management UI:

```text
http://localhost:15672
user: guest
password: guest
```

SQL Server:

```text
localhost,1433
user: sa
password: YourStrong!Pass123
```

## Run backend API

```bash
dotnet restore
dotnet build
dotnet run --project src/Api
```

Swagger:

```text
https://localhost:5001/swagger
```

or check the console output for the exact URL.

## Run outbox worker

In a second terminal:

```bash
dotnet run --project src/Worker
```

The worker reads unprocessed outbox messages from MSSQL and publishes them to RabbitMQ.

## Run tests

```bash
dotnet test
```

## Run Angular frontend

```bash
cd src/AngularApp
npm install
npm start
```

Angular dev server:

```text
http://localhost:4200
```

The Angular app calls `/api/orders`. For local development, configure a proxy to the Web API if needed.

## Example API request

```http
POST /api/orders
Content-Type: application/json

{
  "items": [
    { "productCode": "PLC-001", "quantity": 5 },
    { "productCode": "SCADA-002", "quantity": 2 }
  ]
}
```

## Notes

This project is intentionally small but structured like a serious enterprise baseline. It is suitable as a GitHub article companion and can be extended with:

- separate read database
- inventory microservice
- billing microservice
- retry policy
- dead-letter queue
- cache layer
- authentication
- CI/CD pipeline
