# Release Plan

## Version

Target version: `v1.0.0`

## Included in v1.0.0

- Console booking workflow.
- Standard and student pricing strategies.
- Booking cancellation.
- Active booking list.
- Revenue and popularity analytics.
- JSON persistence.
- xUnit test suite.
- CI configuration.
- Final documentation package.

## Moved to After Course

- Authentication and user roles.
- Real calendar/time-slot scheduling.
- External database provider.
- Web UI.
- Export reports to PDF or Excel.

## Accepted Technical Debt

- Console UI is simple and procedural.
- JSON persistence is enough for the educational release.
- Console flow still needs more automated integration tests.
- Some legacy nested documentation remains under `docs/docs` from earlier iterations.

## Covered Course Topics

- OOP basics, encapsulation, entities.
- Abstractions and interfaces.
- Collections, generics, LINQ.
- Error handling and persistence.
- SOLID principles.
- Strategy and Repository patterns.
- UML documentation.
- Unit testing and CI.
- Refactoring and release hardening.

## Partially Covered Topics

- Async is used in file repository internals, but the public repository interface is synchronous.
- Advanced patterns beyond Strategy/Repository are documented as future extension options.

