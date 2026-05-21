# Architecture Overview

This `Products` service is designed to be part of a distributed, event-driven ecosystem.

```mermaid
flowchart LR
  Gateway["API Gateway / BFF"]
  Products["Products Service"]
  Orders["Orders Service"]
  Payments["Payments Service"]
  Inventory["Inventory Service"]
  Events["Event Bus / Broker"]
  Notifications["Notification Service"]

  Gateway -->|REST / JWT| Products
  Gateway -->|REST / JWT| Orders
  Gateway -->|REST / JWT| Payments

  Products -->|ProductCreated event| Events
  Orders -->|OrderPlaced event| Events
  Payments -->|PaymentCompleted event| Events

  Inventory -->|Subscribe to ProductCreated/OrderPlaced| Events
  Notifications -->|Subscribe to OrderPlaced/PaymentCompleted| Events

  subgraph Consumer Experience
    Gateway
  end

  subgraph Backend Services
    Products
    Orders
    Payments
    Inventory
    Notifications
  end

  subgraph Infrastructure
    Events
  end
```

- `API Gateway` centralizes authentication and routes incoming requests to services.
- `Products Service` owns product catalog lifecycle, exposing health, create and query APIs.
- `Orders Service` consumes product data and emits order events.
- `Payments Service` processes payments and emits completion events.
- `Event Bus` decouples services with asynchronous events like `ProductCreated` and `OrderPlaced`.
- `Notification Service` can react to events and send emails or alerts.
