# Order Tracking Challenge

Order Tracking API for managing the customer orders, delivery and pickup, payments and tracking the order status in real time.

## Technologies
- ASP.NET Core .NET 8
- SQLite
- EF Core 8
- EF Core Power Tools (Development Tool)

## Architecture
We will follow the Layered Architecture to maintain the separation of concerns, improve maintainability and support testing and to avoid more complexity. 

## Development Progress
- Created the SQLite Db and necessary tables to start with - Orders, OrderItems and Branches
- Added the primary keys, foreign keys, check constraints, indexes
- Added sample branches
- Used DB first approach with EF Core Power Tools
- Defined Enums for Fulfillment Type and Order Status
- Added the Branch API - Controller, Service and Repository - Verified the Db is working



## Technical Decisions
Decision|Reason
--|--
Database First | Familiar development approach, explicit control over db schema, constraints and indexes
Enums instead of Lookup Tables | Fulfillment types and order statuses are predefined. Enums reduces unnecesary tables and db queries.
Integer Monetory storage | To avoid the floating point precision issue in SQLite