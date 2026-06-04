using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Infrastructure.Repositories;

/// <summary>
/// Lightweight repository implementation for tests and local experiments.
/// </summary>
public class InMemoryBookingRepository : IBookingRepository
{
    private readonly Dictionary<Guid, Booking> _bookings = new();
    private readonly List<Desk> _desks = new();

    /// <summary>
    /// Saves a booking by its stable identifier.
    /// </summary>
    public void Save(Booking booking)
    {
        _bookings[booking.Id] = booking;
    }

    /// <summary>
    /// Updates an existing booking without scanning the whole collection.
    /// </summary>
    public void Update(Booking booking)
    {
        if (_bookings.ContainsKey(booking.Id))
        {
            _bookings[booking.Id] = booking;
        }
    }

    /// <summary>
    /// Returns all stored bookings.
    /// </summary>
    public List<Booking> GetAll() => _bookings.Values.ToList();

    /// <summary>
    /// Returns configured desks.
    /// </summary>
    public List<Desk> GetAllDesks() => _desks;

    /// <summary>
    /// Adds a desk to the repository.
    /// </summary>
    public void AddDesk(Desk desk)
    {
        _desks.Add(desk);
    }
}
