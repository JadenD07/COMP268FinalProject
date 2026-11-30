## About WWI-API

WWI-API is a .NET 10 Web API for Wide World Importers. It uses repositories to get data and services to map entities to DTOs. The current API provides customer and order endpoints.

Repository: https://github.com/JadenD07/COMP268FinalProject

## The Development Team

Team Diamond

| Name | Role |
| --- | --- |
| Jaden Dijkstra | Developer |
| Harsh Patel | Operations Specialist |

## Project Vision

The Inventory Management Dashboard gives Wide World Importers warehouse managers an overview of inventory levels. The dashboard will include inventory alerts, reorder recommendations, and a supplier overview to improve warehouse communication.

## Current Features

The current code includes these endpoints:

| Method | Route | Controller method | Response |
| --- | --- | --- | --- |
| GET | `/api/Customers` | `CustomersController.GetAll` | List of `CustomerDTO` objects |
| GET | `/api/Customers/{id}` | `CustomersController.GetById` | One `CustomerDTO`, or 404 |
| POST | `/api/Customers` | `CustomersController.Create` | Creates a customer and returns `CustomerDTO` with status 201 |
| GET | `/api/Orders` | `OrdersController.GetAll` | List of `OrderDTO` objects; optional `customerId` query filter |
| GET | `/api/Orders/{id}` | `OrdersController.GetById` | One `OrderDTO`, or 404 |
| GET | `/WeatherForecast` | `WeatherForecastController.Get` | Sample weather data |

`OrderDTO` includes a collection of `OrderLineDTO` objects. The customer and order endpoints use repository and service interfaces registered in `Program.cs`.

Our planned user story is Low Inventory Alerts:

"As a warehouse manager, I want to receive an alert when an item's inventory level falls below the minimum stock level, so that I can reorder the product before it runs out and affects customer orders."

Low inventory alerts are not implemented in the current code.

## Branching Convention

Branches are named `<role>/<short-description>`, for example `dev/low-stock-endpoints` and `ops/workflow-publish`. Nobody pushes straight to `main`. Everything is merged with a pull request that the other member approves. The pipeline has to pass before merging, and the branch is deleted after the merge.
