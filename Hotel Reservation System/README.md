

#  Web API Layer

## 📌 Overview

The **Web API Layer** exposes the system's functionality to external clients via **HTTP endpoints**.  
It acts as an **adapter** between the Application Layer and external consumers such as web clients, mobile apps, or third-party services.

Key responsibilities:

- Accept requests and validate inputs
- Convert requests to **DTOs** and call **Application Services**
- Return structured **HTTP responses** (status codes, headers, data)
- Handle **cross-cutting concerns** like authentication, logging, caching, and error handling
- Configure **Dependency Injection (DI)** for services and repositories
- Integrate **Swagger/OpenAPI** for API documentation and exploration
- Support **middleware** for cross-cutting functionalities

---

## 📂 Structure

WebApi/
├── Controllers/ # Expose endpoints for Guests, Hotels, Rooms, Reservations, Payments
├── Program.cs # Entry point, DI setup, middleware configuration
├── appsettings.json # Configuration (Connection strings, JWT, logging)
├── Extensions/ # Optional: Service registration, middleware helpers
└── Properties/ # Project metadata

---

## 🔑 Key Components

### Controllers

- Thin adapters; **do not contain business logic**
- Accept DTOs from clients
- Call **Application Layer services** to execute commands or queries
- Map service results to HTTP responses

### Program.cs / Startup

- Configure **Dependency Injection** for:
  - Domain services
  - Application services
  - Repositories and Unit of Work
- Configure **Database connection**
- Configure **Swagger/OpenAPI**
- Configure **Middleware**:
  - HTTPS redirection
  - Authorization / Authentication
  - Logging
  - Exception handling

### Middleware

- Handles cross-cutting concerns outside of controllers
- Examples: Error handling, logging, CORS, compression

---

## ⚙️ Principles

- **Thin Controllers:** No domain logic here
- **DTO Communication:** All incoming/outgoing data uses DTOs
- **Separation of Concerns:** Controllers only coordinate requests; Application Layer orchestrates domain
- **Maintainable:** Easy to add new endpoints without touching lower layers
- **Secure:** Handles authentication, authorization, and validation consistently
- **Documented:** Uses Swagger/OpenAPI for self-describing APIs
- **Framework Integration Only:** Integrates middleware, DI, routing, and OpenAPI

---

## ✅ Summary

The **Infrastructure** and **Web API** layers form the technical backbone of the system:

- **Infrastructure:** Implements persistence, repositories, transactions
- **Web API:** Exposes HTTP endpoints and integrates DI, middleware, and API documentation
- Both layers depend on **Application and Domain layers**, not the other way around
- Ensures **clean separation of concerns** and **scalable, maintainable architecture**

