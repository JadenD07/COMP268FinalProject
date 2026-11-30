## About WWI-API

WWI-API is a .NET Core Web API for Wide World Importers. It uses the repository and service pattern, with a service layer that maps entities to DTOs. This sprint adds low inventory alerts for warehouse managers.

## The Development Team

Team Diamond

| Name | Role |
| --- | --- |
| Jaden Dijkstra | Developer |
| Harsh Patel | Operations Specialist |

## Project Vision

The Inventory Management Dashboard gives Wide World Importers warehouse managers an overview of inventory levels. The dashboard will include inventory alerts, reorder recommendations, and a supplier overview to improve warehouse communication.

## Current Features

We are a team of 2, so we picked one user story: Low Inventory Alerts.

"As a warehouse manager, I want to receive an alert when an item's inventory level falls below the minimum stock level, so that I can reorder the product before it runs out and affects customer orders."

TODO: Add the real low inventory endpoint names and routes when they are implemented. No low inventory endpoints were found in the current code.

## Branching Convention

Branches are named `<role>/<short-description>`, for example `dev/low-stock-endpoints` and `ops/workflow-publish`. Nobody pushes straight to `main`. Everything is merged with a pull request that the other member approves. The pipeline has to pass before merging, and the branch is deleted after the merge.
