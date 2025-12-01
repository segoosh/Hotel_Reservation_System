# Application Layer

## 📌 Overview

The **Application Layer** orchestrates **use cases** and **business workflows** by coordinating domain entities via repository interfaces and the Unit of Work pattern.  
It handles **Data Transfer Objects (DTOs)**, **mapping**, and **validation**, without implementing domain rules itself.  

Key responsibilities:

- Orchestrate domain entities to fulfill system use cases
- Map between **DTOs** and domain entities
- Manage transactions using **Unit of Work**
- Validate input and enforce application-level constraints
- Provide a clear API for **Web API** or other clients

> ✅ Note: Domain rules belong in the **Domain Layer**; Application Layer coordinates actions across aggregates and services.

---

## 📂 Structure

Application/
├── Interfaces/ # Service contracts (e.g., IGuestService, IHotelService)
├── Services/ # Implementation of service interfaces
├── DTOs/ # Data Transfer Objects (Create, Update, Read)
├── Mappers/ # Entity ↔ DTO mapping
└── Validators/ # Optional: FluentValidation or custom validators


### Interfaces

Service interfaces define the **contract** for application services, hiding infrastructure details.  
They typically expose **async CRUD operations** for each aggregate.

# Services

Services implement business workflows by orchestrating domain entities and repositories.

Inject IUnitOfWork and repository interfaces

Map DTOs to Entities

Call Domain methods for updates

Save changes via UnitOfWork


# DTOs (Data Transfer Objects)

DTOs define the shape of data flowing in and out of the Application Layer.
They separate the internal domain models from external representations.

# Mappers

Mappers handle conversion between Domain Entities and DTOs.

# Validators (Optional)

Use FluentValidation or custom logic to validate DTOs

Ensures application-layer rules (e.g., required fields, proper formats) before mapping to domain entities

# Application Layer Principles

Orchestration, not business rules – All domain rules stay in the Domain Layer.

DTO-based communication – Services should only return DTOs to external layers.

Transaction handling via UnitOfWork – Commit all changes in one go.

Mapping encapsulation – Use mappers instead of manual copying.

Validation at entry point – Validate DTOs before touching domain entities.

Async operations – All database and repository calls should be asynchronous.

## Best Practices

Keep business rules inside the Domain Layer

Keep Services orchestrating actions across aggregates

Always use DTOs for input/output

Map entities using dedicated Mapper classes

Validate all DTOs before calling Domain entities

Use UnitOfWork to ensure transactional integrity

Avoid exposing Domain Entities outside Application Layer