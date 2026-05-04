# Car Service Hub

A C# WPF desktop application for managing vehicles, service reminders, reports, and service center subscriptions.

## Project Structure

- `src/CarServiceHub.App` — WPF desktop UI
- `src/CarServiceHub.Domain` — Domain models and enums
- `src/CarServiceHub.Data` — EF Core SQLite persistence layer
- `src/CarServiceHub.Services` — Business logic and reporting
- `src/CarServiceHub.Api` — Minimal REST API layer

## Setup

1. Open the solution in Visual Studio or VS Code.
2. Restore NuGet packages.
3. Build the solution.
4. Run `CarServiceHub.App` to launch the desktop application.
5. Optionally run `CarServiceHub.Api` for local REST API access.

## Database

- Uses SQLite with `CarServiceHub.db` in the solution root.
- Includes sample seed data on first run.

## Features

- Add vehicles and track service records.
- Create custom reminders with lead days and recurring frequency.
- In-app notifications for due reminders.
- Generate service and subscription reports.
- Manage service center subscriptions and revenue.
