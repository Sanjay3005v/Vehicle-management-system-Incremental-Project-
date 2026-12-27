# Vehicle Rental Management Console App

A .NET 10 console application for managing rental branches and vehicles using both in-memory lists and a SQL Server database, along with file-based vehicle data and report handling utilities.

## Tech Stack & Dependencies

- **Language & Runtime:** C# / .NET (`net10.0`)
- **Packages** (from `dotnetapp/dotnetapp.csproj`):
  - `System.Data.SqlClient` (`4.8.5`) — SQL Server database connectivity
  - `System.Configuration.ConfigurationManager` (`7.0.0`) — Reading connection strings from configuration
  - `Moq` (`4.20.69`) — Mocking library referenced in the project

## Project Structure

```text
.
├── dotnetapp.slnx
└── dotnetapp/
    ├── dotnetapp.csproj
    ├── Program.cs
    ├── VehicleFileHandler.cs
    ├── Exceptions/
    │   └── DatabaseConnectionException.cs
    ├── Managers/
    │   ├── BranchManager.cs
    │   ├── IBranchManager.cs
    │   ├── IVehicleManager.cs
    │   └── VehicleManager.cs
    └── Models/
        ├── Branch.cs
        └── Vehicle.cs
```

### Key Components

- **`Program.cs`** — Entry point running the interactive `Vehicle Rental Management Console App Menu` loop with 14 options across list-based and database-backed operations.
- **`Models/Branch.cs`** — Represents a rental branch (`BranchId`, `Name`, `Location`, `EstablishedDate`, `Vehicles`).
- **`Models/Vehicle.cs`** — Represents a rental vehicle (`VehicleId`, `Model`, `Type`, `RentalPrice`, `BranchId`).
- **`Managers/IBranchManager.cs` & `Managers/BranchManager.cs`** — Handles adding and listing branches in an in-memory `List<Branch>` and in SQL Server.
- **`Managers/IVehicleManager.cs` & `Managers/VehicleManager.cs`** — Handles adding, listing, finding (by model), editing, and deleting vehicles in an in-memory `List<Vehicle>` and in SQL Server.
- **`VehicleFileHandler.cs`** — Provides `AddVehicleToFile()` (deserializes a sample JSON vehicle record and appends CSV data to `VehicleData.txt`) and `SaveFileAndDirectoryInfoToFile()` (writes file and directory metadata to `VehicleInfoReport.txt`).
- **`Exceptions/DatabaseConnectionException.cs`** — Custom exception thrown when SQL database operations fail.

## Console Menu Features

1. Add Branch to list
2. List Branches from list
3. Add Vehicle to list
4. List Vehicles from list
5. Find Vehicle from list
6. Edit Vehicle in list
7. Delete Vehicle from list
8. Add Branch to DB
9. List Branches from DB
10. Add Vehicle to DB
11. List Vehicles from DB
12. Edit Vehicles in DB
13. Delete Vehicle from DB
14. Exit

## Prerequisites & Configuration

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- For database operations (options 8–13):
  - `BranchManager` and `VehicleManager` look up `ConfigurationManager.ConnectionStrings["appdb"].ConnectionString` (no `App.config` is included in the repository, so an `appdb` connection string must be provided via application configuration).
  - SQL Server tables expected by the queries:
    - `Branches` (`BranchId`, `Name`, `Location`, `EstablishedDate`)
    - `Vehicles` (`VehicleId`, `Model`, `Type`, `RentalPrice`, `BranchId`)

## Build & Run

Build the solution or project:

```bash
dotnet build dotnetapp.slnx
```

Run the console application:

```bash
dotnet run --project dotnetapp/dotnetapp.csproj
```
