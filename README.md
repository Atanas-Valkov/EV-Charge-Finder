<div align="center">

# EVChargeFinder

**Find your next charging station. Track your energy. Share updates with other EV drivers.**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![C%23](https://img.shields.io/badge/C%23-239120?logo=sharp&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework-Core-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)

![EVChargeFinder home page](docs/images/home.webp)

[Overview](#overview) · [Features](#features) · [Architecture](#architecture) · [Database](#database) · [Getting Started](#getting-started)

</div>

## Overview

EVChargeFinder is an ASP.NET Core MVC web application for electric vehicle drivers in Bulgaria. It brings charging station discovery, personal charging records, vehicle specifications and community-reported station issues into one application.

The project was developed as part of the SoftUni ASP.NET Core Advanced course. It demonstrates layered application design, relational data modeling, MVC, asynchronous database access and user-specific functionality.

### Demonstration dataset

| Charging stations | Charging connectors | Charging operators | Solution projects |
| :---: | :---: | :---: | :---: |
| 402 | 933 | 19 | 7 |

These figures reflect the development dataset shown in the application screenshots. Station information and prices are stored data, not a guarantee of current availability or live pricing.

## Features

### Charging station discovery

- Interactive Leaflet map with Mapbox map tiles, color-coded AC, DC and AC/DC station markers, and user geolocation.
- Search by name, address, city or operator.
- Filter by charging type, station status, operator and connector type.
- Station details with location, operator, charging power, connector type, price per kWh and recorded status.
- Paginated station listings.

![Charging station search and map](docs/images/charging-stations.webp)

<details>
<summary>Charging station details</summary>

![Charging station details with connector information](docs/images/station-details.webp)

</details>

### Charging history and analytics

Authenticated users can create, view, edit and delete personal charging sessions, with server-side validation of dates, energy and pricing.

The dashboard summarizes recorded sessions, energy consumption, charging cost and average duration. Chart.js visualizes energy over selectable periods, while filters and pagination help users explore their history.

[View the charging sessions dashboard](docs/images/charging-sessions.webp)

### Personal vehicle management

Users can register their EVs, assign nicknames, edit their vehicles and archive vehicles they no longer use. A shared vehicle specification catalog supports dependent brand, model and modification selection, production year validation and reference information about batteries, range, connector compatibility and charging power.

<details>
<summary>My Cars</summary>

![Personal vehicle list](docs/images/my-cars.webp)

</details>

### Community and station reports

- Submit station issues with a report category, description, optional connector and optional photo.
- Browse reports by search term, type or status.
- Confirm whether an issue remains present through community voting.
- Change an existing vote instead of creating duplicate votes.
- Automatically expire outdated reports. Positive votes can extend the expiration interval according to the report type. Negative-vote rules can expire a report early.

![Community dashboard with recent station reports](docs/images/community.webp)

<details>
<summary>Station report submission form</summary>

![Create a station report](docs/images/create-report.webp)

</details>

### Favorite stations

Authenticated users can save or remove favorite stations through heart buttons in the station list. A personal favorites page provides quick access to their saved stations. AJAX updates the interface without requiring a full page reload for each action.

## Technology Stack

| Area | Technologies |
| --- | --- |
| Backend | C#, .NET 10, ASP.NET Core MVC |
| Data | Entity Framework Core, SQL Server, LINQ |
| Authentication | ASP.NET Core Identity |
| Frontend | Razor Views, HTML, CSS, JavaScript, Bootstrap 5, Bootstrap Icons |
| Interactive components | TomSelect, Chart.js, Fetch API |
| Maps | Leaflet, Mapbox, OpenStreetMap |
| Development | Visual Studio, Git, GitHub |

## Architecture

The solution separates presentation, business logic, persistence and shared definitions across seven projects. Controllers coordinate requests, services implement application behavior, and EF Core manages database operations. Input models and view models define separate boundaries for inbound data and presentation.

```text
EVChargeFinder
├── 01-Web
│   ├── EVChargeFinder
│   ├── EVChargeFinder.InputModels
│   └── EVChargeFinder.ViewModels
├── 02-Services
│   └── EVChargeFinder.Services.Core
├── 03-Data
│   ├── EVChargeFinder.Data
│   └── EVChargeFinder.Data.DbModels
└── 04-Shared
    └── EVChargeFinder.GCommon
```

The following diagram illustrates the logical request flow (rather than an exhaustive project-reference graph).

```mermaid
flowchart TD
    Browser["Browser / Razor UI"] --> Web["MVC controllers"]
    Web --> Input["Input models and validation"]
    Web --> Services["Service interfaces and implementations"]
    Services --> Context["ApplicationDbContext / EF Core"]
    Context --> Database[("SQL Server")]
    Context --> Models["Database entities"]
    Services --> ViewModels["View models"]
    ViewModels --> Web
    Shared["Shared constants and validation rules"] -.-> Input
    Shared -.-> Models
    Background["Report expiration background service"] --> Context
```

### Background processing

A hosted background service checks for outdated station reports while the application is running. Community voting also participates in the report lifecycle. This keeps historical reports visible while preventing expired reports from remaining indefinitely active.

## Database

The relational database contains charging infrastructure, charging sessions, personal cars, vehicle specifications, favorites, station reports and votes, together with ASP.NET Core Identity tables.

- Station operators own multiple charging stations.
- Charging stations have multiple connectors, reports and saved-favorite records.
- Charging sessions reference a connector and a user.
- Cars reference a user and a vehicle specification.
- Station reports reference a station and a user, and optionally a connector.
- Votes reference one report and one user.

Composite unique indexes prevent duplicate favorites for the same user and station, and duplicate vote records for the same user and report.

### Entity Relationship Diagram

![EVChargeFinder database entity relationship diagram](docs/images/database-erd.webp)

*Design overview illustrating the Fundamentals and Advanced schema. The diagram is not a complete migration snapshot: fields marked with a plus sign are design additions that have not all been verified against the current database, and some Identity tables are omitted.*

## Authentication and Security

ASP.NET Core Identity handles registration, login, logout, password hashing and roles. Public station browsing and authenticated user-specific operations are separated through authorization rules.

Security measures implemented in the application include:

- Entity Framework Core LINQ queries instead of manually concatenated SQL.
- Razor output encoding and safer DOM construction for charging station map popups.
- Anti-forgery validation for state-changing form and AJAX requests.
- Server-side validation of identifiers and ownership checks in user-specific operations.
- Configurable Identity password and account-lockout policies.
- HTTPS redirection and HSTS outside the development environment.
- Custom error pages for HTTP 400, 404 and 500 responses.

These measures are not a claim of comprehensive security certification. Automated test coverage and further security review remain future work.

## Getting Started

### Prerequisites

- .NET 10 SDK.
- Visual Studio with the ASP.NET and web development workload, or an equivalent .NET development environment.
- A running Microsoft SQL Server instance accessible from the development machine.
- A Mapbox public access token for the map tiles.

### 1. Clone and open the solution

Clone this repository from GitHub using Visual Studio or Git. Open the EVChargeFinder solution in Visual Studio, select the web project as the startup project and restore NuGet packages.

### 2. Configure local settings

Set the development environment and use **Manage User Secrets** on the startup web project to supply a local connection string and the development seed-user password. The following JSON is an example of the configuration shape expected by the startup code. Replace the values locally and do not commit real credentials.

```json
{
  "ConnectionStrings": {
    "DevConnectionString": "Server=YOUR_SQL_SERVER;Database=EVChargeFinder;Integrated Security=True;TrustServerCertificate=True"
  },
  "SeedUsers": {
    "Password": "REPLACE_WITH_A_STRONG_LOCAL_PASSWORD"
  },
  "Identity": {
    "SignIn": {
      "RequireConfirmedEmail": false,
      "RequireConfirmedAccount": false,
      "RequireConfirmedPhoneNumber": false
    },
    "User": {
      "RequireUniqueEmail": true
    },
    "Lockout": {
      "MaxFailedAccessAttempts": 5,
      "DefaultLockoutTimeSpan": 10
    },
    "Password": {
      "RequireDigit": true,
      "RequireLowercase": true,
      "RequireUppercase": true,
      "RequiredLength": 8,
      "RequiredUniqueChars": 3,
      "RequireNonAlphanumeric": true
    }
  }
}
```

This example assumes Windows integrated authentication for local SQL Server development; adapt it to your own server and authentication method. The lockout duration is expressed in minutes, matching the startup code. The Identity settings belong under the `Identity` key, not `IdentityOptions`. Email confirmation is disabled in this local example because an email delivery service is not configured.

Configure the Mapbox public token using the configuration key referenced by the map partial views. Do not publish private tokens.

### 3. Initialize the database

In Visual Studio, open **Tools → NuGet Package Manager → Package Manager Console**, with EVChargeFinder as the startup project, and run:

```powershell
Update-Database -Project EVChargeFinder.Data -StartupProject EVChargeFinder
```

The EF Core seeding configuration provides initial operator, station, connector, charging-session and vehicle specification data when the database is initialized through migrations. Development role and user seeding runs at application startup.

### 4. Run the application

Select the HTTPS launch profile in Visual Studio and press F5 or Ctrl+F5. Open the local URL shown by the application, register a local account and explore the station map and personal features.

## Future Improvements

- Dedicated administration area and report moderation.
- Automated unit and integration testing.
- Improved concurrency handling for community voting.
- Live charging operator data integrations.
- Production deployment, email delivery and operational monitoring.

## Author

**Atanas Valkov**

SoftUni ASP.NET Core Advanced project · 2026
