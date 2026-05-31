using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Infrastructure.Repositories;

public class InMemoryBookingRepository : IBookingRepository
{
    // Списки для зберігання даних у пам'яті, поки програма працює
    private readonly List<Booking> _bookings = new();
    private readonly List<Desk> _desks = new();

    public void Save(Booking booking)
    {
        _bookings.Add(booking);
    }
    
    public List<Booking> GetAll()
    {
        return _bookings;
    }

    public List<Desk> GetAllDesks()
    {
        return _desks;
    }

    public void AddDesk(Desk desk)
    {
        _desks.Add(desk);
    }
}