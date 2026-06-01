using System;
using System.Linq;
using MyProject.Application.Services;
using MyProject.Domain.Strategies;
using MyProject.Infrastructure.Repositories;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Ініціалізація бази та сервісів
var repository = new FileBookingRepository();

// Якщо база столів порожня, додаємо два базові столи для тестів
if (!repository.GetAllDesks().Any())
{
    repository.AddDesk(new MyProject.Domain.Entities.Desk("Стіл біля вікна", 100m));
    repository.AddDesk(new MyProject.Domain.Entities.Desk("Стіл у тихому кутку", 150m));
}

var bookingService = new BookingService(repository);

// Головний цикл програми
while (true)
{
    Console.WriteLine("\n=== МЕНЮ КОВОРКІНГУ (Ітерація 2) ===");
    Console.WriteLine("1. Забронювати стіл (з вибором тарифу)");
    Console.WriteLine("2. Скасувати бронювання");
    Console.WriteLine("3. Показати всі активні бронювання (LINQ)");
    Console.WriteLine("4. Показати загальний прибуток (Аналітика)");
    Console.WriteLine("5. Популярність столів (Аналітика)");
    Console.WriteLine("0. Вийти");
    Console.Write("Оберіть дію: ");

    var choice = Console.ReadLine();
    if (choice is null)
    {
        Console.WriteLine("\nВвід завершено. Вихід з програми...");
        return;
    }

    switch (choice)
    {
        case "1":
            var desks = repository.GetAllDesks();
            Console.WriteLine("\nДоступні столи:");
            for (int i = 0; i < desks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {desks[i].Name} - {desks[i].PricePerHour} грн/год");
            }
            Console.Write("Оберіть номер столу: ");
            if (!int.TryParse(Console.ReadLine(), out int deskIndex) || deskIndex < 1 || deskIndex > desks.Count)
            {
                Console.WriteLine("Невірний вибір.");
                break;
            }

            Console.Write("Введіть ваше ім'я: ");
            string userName = Console.ReadLine() ?? "Гість";

            Console.Write("Кількість годин: ");
            if (!int.TryParse(Console.ReadLine(), out int hours)) hours = 1;

            Console.WriteLine("Оберіть тариф: 1 - Стандартний, 2 - Студентський (-20%)");
            string tariff = Console.ReadLine() ?? "1";
            
            // Використання патерну Strategy
            IPriceCalculationStrategy strategy = tariff == "2" 
                ? new StudentDiscountStrategy() 
                : new StandardPriceStrategy();

            var result = bookingService.MakeBooking(desks[deskIndex - 1].Id, userName, DateTime.Today, hours, strategy);
            
            if (result.IsSuccess)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                var totalPrice = strategy.CalculatePrice(desks[deskIndex - 1].PricePerHour, hours);
                Console.WriteLine($"УСПІХ: Стіл успішно заброньовано! Сума: {totalPrice} грн. Дані збережено в JSON.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"ПОМИЛКА: {result.ErrorMessage}");
            }
            Console.ResetColor();
            break;

        case "2":
            var activeBookings = bookingService.GetActiveBookings().ToList();
            if (!activeBookings.Any())
            {
                Console.WriteLine("Немає активних бронювань для скасування.");
                break;
            }

            Console.WriteLine("\nАктивні бронювання:");
            for (int i = 0; i < activeBookings.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {activeBookings[i].UserName} (Сума: {activeBookings[i].TotalPrice} грн)");
            }
            Console.Write("Оберіть номер для скасування: ");
            
            if (int.TryParse(Console.ReadLine(), out int cancelIndex) && cancelIndex >= 1 && cancelIndex <= activeBookings.Count)
            {
                var cancelResult = bookingService.CancelBooking(activeBookings[cancelIndex - 1].Id);
                if (cancelResult.IsSuccess)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Бронювання успішно скасовано. JSON оновлено.");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Помилка: {cancelResult.ErrorMessage}");
                }
                Console.ResetColor();
            }
            break;

        case "3":
            Console.WriteLine("\n--- Активні бронювання ---");
            var active = bookingService.GetActiveBookings().ToList();
            if (!active.Any()) Console.WriteLine("Пусто.");
            foreach (var b in active)
            {
                Console.WriteLine($"- {b.UserName} на {b.Date:dd.MM.yyyy}, {b.Hours} год. (Сума: {b.TotalPrice} грн)");
            }
            break;

        case "4":
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\nЗагальний прибуток коворкінгу: {bookingService.CalculateTotalRevenue()} грн");
            Console.ResetColor();
            break;

        case "5":
            Console.WriteLine("\n--- Популярність столів ---");
            var desksDict = repository.GetAllDesks().ToDictionary(d => d.Id, d => d.Name);
            var popularity = bookingService.GetDeskPopularity();
            if (!popularity.Any())
            {
                Console.WriteLine("Пусто.");
                break;
            }

            foreach (var stat in popularity)
            {
                string name = desksDict.ContainsKey(stat.Key) ? desksDict[stat.Key] : "Невідомий стіл";
                Console.WriteLine($"- {name}: {stat.Value} бронювань");
            }
            break;

        case "0":
            Console.WriteLine("Вихід з програми...");
            return;

        default:
            Console.WriteLine("Невідома команда. Спробуйте ще раз.");
            break;
    }
}
