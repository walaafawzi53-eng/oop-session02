# Smart Delivery Management System

## Requirements
- .NET 8 SDK
- Visual Studio, Visual Studio Code, or another C# IDE

## Run
Open a terminal in this folder and execute:

```bash
dotnet run
```

## Project contents
- `Program.cs`: theoretical answers in comments and the complete console application.
- `SmartDeliveryManagementSystem.csproj`: .NET 8 project file.

## Notes
`DeliveryAddress` is kept as a struct. `Shipment` and `DeliveryCenter` are classes.
The `DeliveryCenter` stores at most 20 shipments and provides indexers by integer
position and tracking code, `AddShipment`, `RemoveShipment`, and `PrintAllShipments`.

The supplied Assignment 02 brief refers to validation rules and indexers from
Assignment 01, but Assignment 01 was not included with this upload. This solution
uses sensible validation (non-empty text, positive weight, non-negative fees)
and provides both common indexers so the project is runnable and self-contained.
