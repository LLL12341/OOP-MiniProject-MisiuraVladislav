# Syllabus Coverage

| Topic group | Status | Evidence |
| --- | --- | --- |
| OOP basics | Used | `Booking`, `Desk`, constructors, domain behavior |
| Abstractions, polymorphism, interfaces | Used | `IBookingRepository`, `IPriceCalculationStrategy` |
| Generics, collections, LINQ, delegates | Used | `List<T>`, `Dictionary<TKey,TValue>`, LINQ analytics |
| Error handling and persistence | Used | `Result`, validation failures, JSON repository |
| SOLID | Used | Dependency inversion through repository and pricing interfaces |
| Patterns | Used | Strategy, Repository |
| UML | Used | `docs/architecture.puml`, `docs/use-cases.puml` |
| Testing | Used | xUnit and Moq tests |
| Refactoring | Used | final service/repository cleanup |
| Async | Partially used | async file read/write inside `FileBookingRepository` |
| Extended analytics | Added | desk popularity and total revenue |

## Final Extensions

- Corrected dictionary-backed in-memory repository.
- Added workflow tests.
- Added release, demo, defense, and final report documentation.
- Added UML artifacts for final architecture review.

