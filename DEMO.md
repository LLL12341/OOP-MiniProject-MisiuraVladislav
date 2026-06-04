# Demo Script

Target duration: 3-5 minutes.

## 1. Start

Run:

```powershell
dotnet run --project src/MyProject.Console/MyProject.Console.csproj
```

Show that the menu opens and that two default desks are created if the JSON file has no desks.

## 2. Main Scenario

1. Choose `1`.
2. Select a desk.
3. Enter a user name.
4. Enter `2` hours.
5. Choose student tariff `2`.
6. Show success message and calculated discounted price.

Explain that `BookingService` uses `IPriceCalculationStrategy`, so the pricing behavior is replaceable.

## 3. Analytics

1. Choose `3` to show active bookings.
2. Choose `4` to show total revenue.
3. Choose `5` to show desk popularity.

Explain that these operations use LINQ aggregation over repository data.

## 4. Negative Scenario

Choose booking again for the same desk and date. The service rejects the duplicate booking.

## 5. Persistence

Exit with `0`, start the app again, and show that previous bookings are still available from `database.json`.

## 6. Architecture Note

Close with the layer split: Domain, Application, Infrastructure, Console, Tests.

