using System.Collections.Generic;
using System.Linq;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Infrastructure.Repositories;

public class InMemoryBookingRepository : IBookingRepository
{
    private readonly List<Booking> _bookings = new();
    private readonly List<Desk> _desks = new();

    public void Save(Booking booking)
    {
        _bookings.Add(booking);
    }

    // 👇 ДОДАНИЙ МЕТОД UPDATE ЩОБ ВИПРАВИТИ ПОМИЛКУ 👇
    public void Update(Booking booking)
    {
        // У пам'яті об'єкт оновлюється автоматично за посиланням,
        // але для дотримання контракту інтерфейсу цей метод обов'язковий.
        var index = _bookings.FindIndex(b => b.Id == booking.Id);
        if (index != -1)
        {
            _bookings[index] = booking;
        }
    }
    // 👆 ========================================== 👆

    public List<Booking> GetAll() => _bookings;

    public List<Desk> GetAllDesks() => _desks;

    public void AddDesk(Desk desk)
    {
        _desks.Add(desk);
    }
}