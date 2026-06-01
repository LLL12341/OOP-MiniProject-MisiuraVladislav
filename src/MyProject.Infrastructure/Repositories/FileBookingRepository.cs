using System.Text.Json;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Infrastructure.Repositories;

public class FileBookingRepository : IBookingRepository
{
    private readonly string _filePath;
    private List<Booking> _bookings = new();
    private List<Desk> _desks = new();

    public FileBookingRepository(string? filePath = null)
    {
        _filePath = filePath ?? ResolveDatabasePath();
        LoadDataAsync().GetAwaiter().GetResult();
    }

    public void Save(Booking booking)
    {
        _bookings.Add(booking);
        SaveDataAsync().GetAwaiter().GetResult();
    }

    public void Update(Booking booking)
    {
        SaveDataAsync().GetAwaiter().GetResult();
    }

    public List<Booking> GetAll() => _bookings;

    public List<Desk> GetAllDesks() => _desks;

    public void AddDesk(Desk desk)
    {
        _desks.Add(desk);
        SaveDataAsync().GetAwaiter().GetResult();
    }

    private async Task SaveDataAsync()
    {
        var data = new DatabaseState { Desks = _desks, Bookings = _bookings };
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(data, options);

        await File.WriteAllTextAsync(_filePath, json);
    }

    private async Task LoadDataAsync()
    {
        if (!File.Exists(_filePath))
        {
            return;
        }

        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            var data = JsonSerializer.Deserialize<DatabaseState>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (data != null)
            {
                _desks = data.Desks ?? new List<Desk>();
                _bookings = data.Bookings ?? new List<Booking>();

                if (NormalizeLoadedBookings())
                {
                    await SaveDataAsync();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[УВАГА] Файл даних пошкоджено або його неможливо прочитати ({ex.Message}). Створюємо нову базу.");
        }
    }

    private bool NormalizeLoadedBookings()
    {
        var changed = false;

        foreach (var booking in _bookings)
        {
            if (booking.Hours <= 0)
            {
                booking.Hours = 1;
                changed = true;
            }

            if (booking.TotalPrice <= 0)
            {
                var desk = _desks.FirstOrDefault(d => d.Id == booking.DeskId);
                if (desk != null)
                {
                    booking.TotalPrice = desk.PricePerHour * booking.Hours;
                    changed = true;
                }
            }
        }

        return changed;
    }

    private static string ResolveDatabasePath()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (directory != null)
        {
            var candidate = Path.Combine(directory.FullName, "database.json");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return Path.Combine(Directory.GetCurrentDirectory(), "database.json");
    }

    private class DatabaseState
    {
        public List<Desk> Desks { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();
    }
}
