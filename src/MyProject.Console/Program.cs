using System;
using MyProject.Application.Services;
using MyProject.Domain.Entities;
using MyProject.Infrastructure.Repositories;

// Налаштування для коректного відображення українського тексту в консолі Windows
Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. Ініціалізуємо інфраструктуру (сховище даних у пам'яті)
var repository = new InMemoryBookingRepository();

// Додамо один тестовий стіл у систему, щоб користувачу було що бронювати
var sampleDesk = new Desk("Робоче місце №5 (біля вікна)", 120.00m);
repository.AddDesk(sampleDesk);

// 2. Створюємо сервіс бізнес-логіки та передаємо йому сховище через конструктор (DI)
var bookingService = new BookingService(repository);

Console.WriteLine("=== СИСТЕМА БРОНЮВАННЯ КОВОРКІНГУ (Ітерація 1) ===");
Console.WriteLine($"Доступний ресурс: {sampleDesk.Name} | Ціна: {sampleDesk.PricePerHour} грн/год.");
Console.WriteLine("--------------------------------------------------");

// Запитуємо ім'я користувача
Console.Write("Введіть ваше ім'я для здійснення бронювання: ");
string userName = Console.ReadLine() ?? "Гість";

// Для демонстрації бронюємо на сьогоднішню дату
DateTime bookingDate = DateTime.Today;

Console.WriteLine($"\nНадсилаємо запит на бронювання столу на сьогодні ({bookingDate.ToShortDateString()})...");

// 3. Викликаємо наш вертикальний зріз: Console -> Application Service -> Domain Rules -> Repository
var firstResult = bookingService.MakeBooking(sampleDesk.Id, userName, bookingDate);

// 4. Обробка результату (Result Pattern)
if (firstResult.IsSuccess)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"УСПІХ: Стіл успішно заброньовано для клієнта {userName}!");
    Console.ResetColor();
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"ПОМИЛКА: {firstResult.ErrorMessage}");
    Console.ResetColor();
}

// 5. Перевірка бізнес-правила (спроба повторного бронювання того ж столу на ту ж дату)
Console.WriteLine("\n--- Перевірка системи надійності (Double-Booking) ---");
Console.WriteLine("Спробуємо ще раз надіслати запит на цей же стіл і дату від іншого імені...");

var secondResult = bookingService.MakeBooking(sampleDesk.Id, "Андрій", bookingDate);

if (secondResult.IsSuccess)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("УСПІХ: Повторне бронювання пройшло (це баг архітектури!)");
    Console.ResetColor();
}
else
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"СИСТЕМА ЗАХИСТИЛА ДАНІ: {secondResult.ErrorMessage}");
    Console.ResetColor();
}

Console.WriteLine("\nДемонстрацію першої ітерації завершено.");