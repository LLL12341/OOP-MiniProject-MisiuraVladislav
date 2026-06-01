using System.Text.Json;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Infrastructure.Repositories;

public class FileBookingRepository : IBookingRepository
{
    private readonly string _filePath = "database.json";
    private List<Booking> _bookings = new();
    private List<Desk> _desks = new();

    public FileBookingRepository()
    {
        // При старті програми намагаємося відновити дані з файлу
        LoadDataAsync().GetAwaiter().GetResult();
    }

    public void Save(Booking booking)
    {
        _bookings.Add(booking);
        // Асинхронно зберігаємо у файл при кожному новому бронюванні
        SaveDataAsync().GetAwaiter().GetResult();
    }

    // 👇 ОСЬ НАШ НОВИЙ МЕТОД UPDATE 👇
    public void Update(Booking booking)
    {
        // Оскільки стан об'єкта вже змінився в пам'яті, просто перезаписуємо файл
        SaveDataAsync().GetAwaiter().GetResult();
    }
    // 👆 ============================= 👆

    public List<Booking> GetAll() => _bookings;
    
    public List<Desk> GetAllDesks() => _desks;
    
    public void AddDesk(Desk desk)
    {
        _desks.Add(desk);
        SaveDataAsync().GetAwaiter().GetResult();
    }

    // --- Асинхронні методи I/O для роботи з файлом ---
    
    private async Task SaveDataAsync()
    {
        var data = new DatabaseState { Desks = _desks, Bookings = _bookings };
        var options = new JsonSerializerOptions { WriteIndented = true };
        
        string json = JsonSerializer.Serialize(data, options);
        await File.WriteAllTextAsync(_filePath, json);
    }

    private async Task LoadDataAsync()
    {
        if (!File.Exists(_filePath)) return; // Файлу ще немає

        try
        {
            string json = await File.ReadAllTextAsync(_filePath);
            var data = JsonSerializer.Deserialize<DatabaseState>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            if (data != null)
            {
                _desks = data.Desks ?? new List<Desk>();
                _bookings = data.Bookings ?? new List<Booking>();
            }
        }
        catch (Exception ex)
        {
            // Обробка пошкодженого JSON (вимога лаби)
            Console.WriteLine($"\n[УВАГА] Файл даних пошкоджено або відсутній ({ex.Message}). Створюємо нову базу.");
        }
    }

    // Клас-контейнер для збереження всього стану
    private class DatabaseState
    {
        public List<Desk> Desks { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();
    }
}