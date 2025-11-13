# Shipping API

A modular .NET 9 microservice for managing courier integrations (DHL). 
Supports rate calculation, shipment creation, pickup creation, and AWB tracking with extensible multi-courier architecture.

# Features

## Modular courier integration layer
- DHL implementation using REST client & AutoMapper
- Easily extendable for additional couriers
## Unified service abstraction
- ICourierManager defines all core operations
- IShippingService dispatches requests per courier
## Database persistence
- AWB and tracking stored in PostgreSQL with ShippingDbContext
## Automated testing
- Full integration tests using WebApplicationFactory and in-memory hosting with independent containerized PostgreSQL
## Containerized environment
- Docker Compose setup for API + PostgreSQL 17

# Engineering Considerations & Architecture Decisions

## 1. Architecture Overview
- API Controller - IShippingService - EF Core Repository - ICourierManager (DHL) - Courier Client (HTTP)
- Controller Layer — defines the courier endpoints
- Service Layer — decouples API logic from courier-specific clients
- Courier Managers — encapsulate integration logic per provider
- Repository Layer — handles persistence for AWB and tracking entities
- Mapping Layer — AutoMapper converts between generic and courier-specific DTOs

## 2. Extensibility

Each courier implements ICourierManager interface.

To add a new courier:
- Implement ICourierManager
- Register it in CourierFactory
- Add mapping profiles for requests/responses

## 3. Error Handling

Controllers catch and log exceptions, returning:
- 400 for canceled operations
- 500 for unexpected errors
- Each service method validates input and throws explicit exceptions (e.g. missing AWB, no Tracking, etc.)

## 4. Persistence Approach

- Table AWBs: stores courier code and number
- Table AwbTrackings: stores status, location, and timestamps

Repositories:
- SaveAwbIfNotExistsAsync — inserts new AWB
- SaveAwbTrackingAsync — persists status/location updates

## 5. Testing

Integration tests cover:
- Rate calculation
- Shipment creation
- Pickup creation
- AWB tracking for both cases: TrackShipmentByAwb and TrackAWB

Tests use WebApplicationFactory<Program> and local EF Core database.

## Why this design? A honest walkthrough

### Factory + strategy over hard switches. 
- I routed every operation through IShippingService - ICourierFactory - ICourierManager because I want the controller and app layer to stay stable while couriers come and go. I did this because adding a second courier should be one file and one DI registration (and by case specific DTO), not a series of if/else edits scattered across the codebase. It’s the cleanest way to scale to many more without touching public endpoints.

### Generic contracts with courier-specific mapping.
- I kept the app contract generic (RateRequest, CreateShipmentRequest, etc.) and pushed vendors into AutoMapper profiles. I did this because I want compile-time safety and testable mapping rules, but I don’t want DHL’s DTOs to leak into controllers or the database. The result: the core API stays consistent, and each manager owns its translation to the courier’s business logic.

### A thin HTTP client with explicit query builders.
- I pulled query construction into small helpers, for example a BuildRateQuery and a similar one for tracking and get-image. I did this because hand-built query strings with invariant decimal formatting are easy to reason about, easy to diff in logs, and avoid culture bugs. A single SendAsync<T> path centralizes headers, error surfacing, and JSON options so we rule over the failures.

### Basic auth and mock constraints called out early.
- For DHL’s mock, the Authorization header must be Basic base64(key:secret) and tracking only works with their published test waybills. I did this because integration friction usually hides in auth and test data; making it explicit prevents mysterious 401/404 time vampires.

### Simple persistence, append-only tracking.
- I store AWBs and tracking snapshots with timestamps. I did this because a log of status changes is far more useful in support and audits than a single mutable row. Keeping entities minimal also keeps migrations and test data at its simplest.

### Tests that reflect user journeys.
- I wrote integration tests around the real endpoints: rates, shipment, pickup, tracking, and the label flow. I did this because nothing proves wiring like hitting the API end-to-end. The service remains thin on purpose; most logic sits at the edges (mapping, HTTP, serialization) where tests provide the highest return.

# How to Run
Prerequisites:
- .NET 9 SDK
- Docker

## 1. Clone the repository

git clone https://github.com/daviddulau/ShippingApi.git
cd shipping-api

## 2. Run with Docker Compose

- docker compose up --build

This launch up:
- shipping-api (.NET API)
- postgres 17 database

# API Endpoints

| Endpoint                    |Method| Description                                        |
| --------------------------- | ---- | ---------------------------------                  |
| /Courier/GetRate            | GET  | Retrieves courier shipping rates                   |
| /Courier/CreateShipping     | POST | Creates a shipment and stores AWB                  |
| /Courier/CreatePickup       | POST | Schedules a pickup                                 |
| /Courier/TrackShipmentByAwb | GET  | Tracks shipment via AWB                            |
| /Courier/TrackAWB           | POST | Tracks and persists AWB details                    |
| /Courier/GetShippingLabel   | GET  | Retrieves the shipping label (PDF) for a given AWB |

# Technologies

- .NET 9 Web API
- Entity Framework Core
- AutoMapper
- xUnit (integration testing)
- PostgreSQL 17
- Docker Compose

# Future improvements
- Add caching for rate checks
- Put retry & circuit breaker policies like Polly
- Add PDF label (GetShippingLabel)
