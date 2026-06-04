# Changelog

## [1.0.0] - 2026-06-04

### Added

- Final release documentation package.
- Demo script, defense Q&A, and course coverage matrix.
- Workflow tests for invalid booking duration and student discount.
- UML artifacts for architecture and use cases.

### Changed

- CI now targets .NET SDK 9.0 to match project target frameworks.
- `BookingService` now uses the shared Domain `Result` type instead of a duplicated local class.
- In-memory repository now uses `Dictionary<Guid, Booking>` for booking updates.
- Public application and infrastructure APIs now include focused XML comments.

### Fixed

- Fixed full solution build failure in `InMemoryBookingRepository`.
- Removed empty placeholder test and replaced it with meaningful workflow coverage.

