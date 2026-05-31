using MyProject.Domain.Common;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Application.Services;

public class BookingService
{
    private readonly IBookingRepository _repository;

    // Працюємо через інтерфейс (Dependency Injection)
    public BookingService(IBookingRepository repository)
    {
        _repository = repository;
    }

    public Result MakeBooking(Guid deskId, string userName, DateTime date)
    {
        // 1. Отримуємо всі наявні бронювання
        var allBookings = _repository.GetAll();

        // 2. Бізнес-правило: Перевіряємо, чи цей стіл уже заброньований на цю дату
        bool isAlreadyBooked = allBookings.Any(b => b.DeskId == deskId && b.Date.Date == date.Date);
        
        if (isAlreadyBooked)
        {
            return Result.Failure("Вибачте, цей стіл уже зайнятий на цю дату!");
        }

        // 3. Якщо стіл вільний — створюємо об'єкт бронювання і зберігаємо через репозиторій
        var booking = new Booking(deskId, userName, date);
        _repository.Save(booking);

        return Result.Success();
    }
}