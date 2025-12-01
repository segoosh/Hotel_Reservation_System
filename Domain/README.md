# 🏨 Hotel Reservation System 

## 📌 Project Overview

The **Hotel Reservation System** is designed to manage hotels, rooms, guests, reservations, and payments.  
It is built using **Clean Architecture** and **Domain-Driven Design (DDD)** principles, focusing on:

- Separation of concerns
- Maintainability and testability
- Clear dependency flows (Domain → Application → Infrastructure → Web API)

This README provides a **comprehensive guide** to the structure, components, principles, and usage of the system.

---

# 1️⃣ Domain Layer

## 📌 Overview

The **Domain Layer** is the core of the system. It contains **business rules, entities, aggregates, and value objects**.  
It is completely independent of infrastructure, database, or frameworks, ensuring testability and consistency.

## 📂 Structure

Domain/
├── Entities/ # Aggregate roots and entities
│ ├── Guests/
│ ├── Hotels/
│ ├── Rooms/
│ ├── Reservations/
│ └── Payments/
├── ValueObjects/ # Immutable objects (Email, Address, DateRange)
├── Seedwork/ # Base classes like BaseEntity, AggregateRoot
└── Interfaces/ # Repository contracts

## 🔑 Key Components

### Entities
- **Hotel**: Aggregate root containing Address, StarRating, and list of Rooms.
- **Room**: Part of Hotel aggregate; contains RoomNumber, Type, Capacity, Price, Status.
- **Guest**: Represents a user; contains Name, Email (Value Object), PhoneNumber, and Reservations.
- **Reservation**: Contains Guest, Room, DateRange, TotalPrice, Status.
- **Payment**: Linked to Reservation; includes Amount, PaymentMethod, Status.

### Value Objects
- **Email**: Validates email format and ensures correct data entry.
- **Address**: Contains Street, City, State, Country, ZipCode.
- **DateRange**: Represents booking period with StartDate and EndDate.

### Interfaces
- Repository interfaces abstract persistence, e.g.:



# Domain Principles

Encapsulation & Behavior-Driven Design
Entities manage their own state with methods like UpdateName, AddRoom, UpdateAddress, rather than exposing public setters.

Aggregate Consistency
Only aggregate roots (Hotel, Guest) can modify their aggregates to maintain invariants.

Framework Independence
No references to EF Core, any infrastructure. Fully testable in isolation.

Validation Inside Value Objects
Ensures data correctness before interacting with other layers.

Single Responsibility
Each entity and value object has a clear, focused responsibility.
