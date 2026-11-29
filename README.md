# E-Commerce Web API

An E-Commerce backend Web API built with **ASP.NET Core** and **C#**, structured around **Onion Architecture** with clear separation of concerns across domain, persistence, service abstraction/implementation, shared DTOs/models, and presentation layers.

## Architecture & Layers

- **Domain**: Core entities (`Product`, `Order`, `OrderItem`, `CustomerBasket`, `BasketItem`, `DeliveryMethod`, `Address`, `ApplicationUser`, etc.), contracts/interfaces (`IGenericRepository`, `IUnitOfWork`, `ICacheRepository`, `IDataSeeding`, `ISpecification`), and custom domain exceptions.
- **Persistence**: Entity Framework Core `DbContext` configurations (`StoreDbContext`, `StoreIdentityDbContext`), entity configurations, migrations, JSON data seeding (`brands.json`, `types.json`, `products.json`, `delivery.json`), repository & unit of work implementations, and caching persistence.
- **ServiceAbstraction**: Service interfaces (`IProductServices`, `IBasketService`, `IOrderService`, `IPaymentService`, `IAuthenticationService`, `ICacheService`, `IServicesManager`).
- **ServiceImplementation**: Business logic implementation, specification evaluators, and AutoMapper profiles (`ProductProfile`, `BasketProfile`, `OrderProfile`, `IdentityProfile`).
- **Shared**: Data Transfer Objects (DTOs), sorting/query parameter models, pagination models, and error response models.
- **Presentation & API (`E-Commerce`)**: API controllers (`ProductController`, `BasketController`, `OrderController`, `PaymentController`, `AuthenticationController`), custom exception handling middleware, caching attributes, and service registrations.

## Key Capabilities & Integrations

- **Catalog & Filtering**: Product listing with filtering, sorting, and pagination using the Specification pattern.
- **Shopping Basket**: Basket management backed by caching (`ICacheService` / `CacheService` with Redis).
- **Orders & Checkout**: Order creation, retrieval, and delivery methods handling.
- **Payments**: Payment processing integration (`IPaymentService` / `PaymentService` with Stripe) and payment intent tracking on orders.
- **Authentication & Identity**: User registration, login, and address management via ASP.NET Core Identity.

## Configuration & Secrets

Sensitive settings (such as database connection strings, JWT configuration, and Stripe keys) should be stored locally using **.NET User Secrets** (`dotnet user-secrets`) or environment variables rather than committing real secrets to source control.

## Getting Started

1. Clone the repository:
   ```bash
   git clone [https://github.com/Abdalla122issa/E-Commerce-WebAPI.git](https://github.com/Abdalla122issa/E-Commerce-WebAPI.git)
