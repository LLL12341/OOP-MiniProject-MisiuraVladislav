# User Guide

## Start the Application

Run:

```powershell
dotnet run --project src/MyProject.Console/MyProject.Console.csproj
```

The menu appears in the console. Enter a number and press Enter.

## Main Actions

1. Book a desk: choose a desk, enter a user name, enter the number of hours, and select a tariff.
2. Cancel a booking: choose an active booking from the list.
3. Show active bookings: review current bookings filtered by active status.
4. Show total revenue: calculate revenue from active and completed bookings.
5. Show desk popularity: see how many bookings each desk has.
0. Exit.

## Tariffs

- Standard tariff: full hourly price.
- Student tariff: 20 percent discount.

## Data Persistence

Bookings and desks are saved to `database.json`. After restarting the application, the file is loaded again, so the previous state is restored.

## Negative Scenario

If the user enters an invalid desk number, the program rejects the choice. If the duration is zero or negative, the booking service returns a failure and does not save a booking.

