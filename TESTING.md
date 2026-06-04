# Testing

## Test Strategy

Critical areas:

- Booking validation.
- Student discount calculation.
- Duplicate booking prevention.
- Revenue aggregation.
- Desk popularity aggregation.
- Cancellation rules.
- JSON persistence smoke checks through the console scenario.

## Automated Tests

The project uses xUnit and Moq. Current tests cover:

- Revenue excludes cancelled bookings.
- Desk popularity groups bookings by desk ID.
- Invalid duration is rejected.
- Student discount saves the expected total price.

Run:

```powershell
dotnet test
```

## Coverage

Coverage can be collected with:

```powershell
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=json
```

Latest local result:

- Total line coverage: 38.86%.
- Application line coverage: 60.46%.
- Domain line coverage: 79.59%.
- Infrastructure line coverage: 9.9%.

The existing `coverage.json` file is kept as a local coverage artifact. The release goal is to keep service-level behavior covered first, because it carries the highest business risk.

## Remaining Risks

- Console input flow is verified mostly by manual demo.
- File corruption recovery exists in `FileBookingRepository`, but deeper edge cases can be expanded with temporary-file integration tests.
