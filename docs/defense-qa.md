# Defense Q&A

## Why use Clean Architecture?

It keeps business rules independent from console UI and file storage. This makes testing easier and allows another UI or repository implementation later.

## Which pattern is most visible?

Strategy is used for pricing. `StandardPriceStrategy` and `StudentDiscountStrategy` implement the same interface and can be swapped without changing the booking workflow.

## Why use Repository?

`IBookingRepository` hides storage details from `BookingService`. The service can work with file storage or an in-memory repository.

## What was hardened in the final iteration?

The full solution build was fixed, the in-memory repository key type was corrected to `Guid`, duplicate `Result` code was removed, and the documentation package was completed.

## What data structure was analyzed?

`Dictionary<Guid, Booking>` in the in-memory repository. It is appropriate because each booking has a unique ID and updates can use direct key lookup.

## How is persistence implemented?

`FileBookingRepository` serializes desks and bookings to `database.json` using `System.Text.Json`.

## What tests are most important?

Service-level tests are most important because they verify business behavior without depending on console input.

## What remains outside scope?

Authentication, real time-slot scheduling, database server integration, and a web UI.

