# Order Tracking Challenge

Order Tracking API for managing the customer orders, delivery and pickup, payments and tracking the order status in real time.

## Technologies
- ASP.NET Core .NET 8
- SQLite
- EF Core 8
- EF Core Power Tools (Development Tool)

## Architecture
The application follows Layered Architecture to maintain the separation of concerns, improve maintainability and support testing and to avoid more complexity. 

## Development Progress
- Created the SQLite Db and necessary tables to start with - Orders, OrderItems and Branches
- Added the primary keys, foreign keys, check constraints, indexes
- Added sample branches
- Used DB first approach with EF Core Power Tools
- Defined Enums for Fulfillment Type and Order Status
- Added the Branch API - Controller, Service and Repository - Verified the Db is working
- Integrated ASP.NET Core Identity for registration and authentication
- Secured the Branch API and validated using Swagger Authorize
- Integrated the DummyJson API, SQLLite based Caching, configurable cache expiration and fallback to previously syncronized data. 
- Global Exception Handling done
- Extended db schema for order lifecycle and payement tracking
- Added Request DTOs and Repository for order creation
- Added the OrderService and the business for logic for the order creation
- Added the Controller, optimized the service (business logic)
- Implemented Order filtering, details and cancellation
- Payment flow implemented

## Pending Tasks
- Payment restart recovery testing
- Email simulation
- Duplicate email prevention
- Automatic fulfillment status progression
- SignalR realTime status Updates
- Angular FrontEnd

## Proposed Implementation
 - Email Simulation: - The OrderEmails table is already created. A background worker would process pending emails and update their status. A unique constraint on OrderId prevents duplicate email records. 
 - Automatic Status Progressing: Extend the background worker to update the order status based on the fulfillment type after configurable time intervals.
 - SignalR: Integrate SignalR to notify the respective customer whenever the order status changes.


## Technical Decisions
Decision|Reason
--|--
Database First | Familiar development approach, explicit control over db schema, constraints and indexes
Enums instead of Lookup Tables | Fulfillment types and order statuses are predefined. Enums reduces unnecesary tables and db queries.
Integer Monetory storage | To avoid the floating point precision issue in SQLite
ASP.NET Core Identity|Provides built-in secure user management and reduces the custom authentication complexity
Separate Authentication DbContext | separate identity migrations from db first business entities while using the same db
Built-in Bearer Tokens|uses ASP.NET Core Identity's built-in token generation, validation and refresh mechanisms, to reduce the development complexity and the riskof security vulnurabilities.
Discount Percentage | Assuming Discount percentage is not calculated for this assessment. 
Delivery Fee | Assuming its configurable and adding in the appsettings.json file
