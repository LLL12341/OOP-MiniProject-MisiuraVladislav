# Developer Guide

## Architecture

The solution follows a layered structure:

- Domain contains business entities, repository contracts, pricing strategies, and shared result objects.
- Application contains use cases in `BookingService`.
- Infrastructure contains repository implementations.
- Console contains the user interface and composition root.

Dependencies point inward: Console depends on Application and Infrastructure; Application depends on Domain; Infrastructure depends on Domain.

## Extension Rules

- Add new business rules in Domain entities or Application services.
- Add new storage implementations by implementing `IBookingRepository`.
- Add new pricing options by implementing `IPriceCalculationStrategy`.
- Keep console input/output in `MyProject.Console`; do not mix UI code into Domain.

## Useful Commands

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/MyProject.Console/MyProject.Console.csproj
```

## Public APIs

Key public APIs now include XML comments where they clarify purpose:

- `BookingService.MakeBooking`
- `BookingService.CancelBooking`
- `BookingService.CalculateTotalRevenue`
- `BookingService.GetDeskPopularity`
- `InMemoryBookingRepository`

## Data Structures

The in-memory repository stores bookings in `Dictionary<Guid, Booking>`. This gives constant-time lookup and update by booking ID for repository update operations. Desks remain in a list because the app displays them in insertion order and the desk list is small.

