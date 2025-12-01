# Infrastructure Layer

## 📌 Overview

The **Infrastructure Layer** is responsible for providing **concrete implementations** of domain interfaces, connecting the system to external resources such as:

- Relational databases (e.g., SQL Server via EF Core or Dapper)
- File storage
- External APIs or messaging systems

It acts as the **bridge between the Domain Layer and the real world**, ensuring that domain logic remains independent of technical concerns.  

Key responsibilities:

- Implement repository interfaces defined in the Domain Layer
- Manage **database transactions** via Unit of Work
- Provide data access using **EF Core, Dapper, or any ORM**
- Apply database-specific configurations (e.g., table names, relationships)
- Ensure **persistence, consistency, and integrity** of aggregates

---

## 📂 Structure

Infrastructure/
├── Data/ # ApplicationDbContext, DbSet<TEntity>, migrations
├── Repositories/ # Concrete implementations of repository interfaces
├── UnitOfWorks/ # Implements IUnitOfWork for transactional operations
├── Configurations/ # EF Core Fluent API configurations for entities

---

## 🔑 Key Components

### Data

- **ApplicationDbContext**  
  Manages **DbSets** for each entity and is responsible for EF Core tracking and database connections.  
  Includes **Fluent API configuration** to define relationships, constraints, and table mappings.

### Repositories

- Implement domain repository interfaces (e.g., `IHotelRepository`, `IGuestRepository`)
- Handle **CRUD operations** for each aggregate root
- Utilize EF Core or Dapper for efficient queries
- Ensure **aggregate consistency** by including related entities (e.g., Hotel with Rooms)

### Unit of Work

- Provides a **single point** for committing changes to the database
- Coordinates **multiple repositories** in a single transaction
- Ensures **atomicity**, preventing partial updates

### Configurations

- Centralized Fluent API or mapping configurations
- Defines table names, column types, relationships, indexes, and constraints
- Keeps the DbContext clean and maintainable

---

##  Principles

- **Dependency Inversion:** Infrastructure depends on **Domain interfaces**, not the other way around
- **Single Responsibility:** Each repository or service handles one entity or function
- **Transaction Management:** Use Unit of Work to encapsulate multiple changes
- **Persistence Layer Only:** No business logic should reside here
- **Separation of Concerns:** Infrastructure layer only deals with technical implementation details
- **Scalability Ready:** Can switch from EF Core to Dapper, or even external services, without touching Domain logic

