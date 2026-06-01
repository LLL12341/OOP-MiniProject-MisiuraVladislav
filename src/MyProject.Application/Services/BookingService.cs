using System;
using System.Linq;
using System.Collections.Generic;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;
using MyProject.Domain.Strategies;
using MyProject.Domain.Enums;

namespace MyProject.Application.Services;

// Відновлений клас Result для обробки успіху/помилок
public class Result
{
    public bool IsSuccess { get; }
    public string ErrorMessage { get; }

    private Result(bool isSuccess, string errorMessage)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }

    public static Result Success() => new Result(true, string.Empty);
    public static Result Failure(string errorMessage) => new Result(false, errorMessage);
}

public class BookingService
{
    private readonly IBookingRepository _repository;

    public BookingService(IBookingRepository repository)
    {
        _repository = repository;
    }

    public Result MakeBooking(Guid deskId, string userName, DateTime date, int hours, IPriceCalculationStrategy priceStrategy)
    {
        if (hours <= 0) return Result.Failure("Кількість годин має бути більшою за 0.");

        var desk = _repository.GetAllDesks().FirstOrDefault(d => d.Id == deskId);
        if (desk == null) return Result.Failure("Стіл не знайдено.");

        bool isBooked = _repository.GetAll()
            .Any(b => b.DeskId == deskId && b.Date.Date == date.Date && b.Status == BookingStatus.Active);

        if (isBooked) return Result.Failure("Стіл вже зайнятий на цю дату.");

        decimal totalPrice = priceStrategy.CalculatePrice(desk.PricePerHour, hours);
        
        var booking = new Booking(deskId, userName, date, hours, totalPrice);
        _repository.Save(booking);
        
        return Result.Success();
    }

    public Result CancelBooking(Guid bookingId)
    {
        var booking = _repository.GetAll().FirstOrDefault(b => b.Id == bookingId);
        if (booking == null) return Result.Failure("Бронювання не знайдено.");

        try
        {
            booking.Cancel();
            _repository.Update(booking);
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    // --- LINQ ЗАПИТИ ---

    public IEnumerable<Booking> GetActiveBookings() =>
        _repository.GetAll().Where(b => b.Status == BookingStatus.Active);

    public IEnumerable<Booking> GetBookingsByUser(string userName) =>
        _repository.GetAll().Where(b => b.UserName.Contains(userName, StringComparison.OrdinalIgnoreCase));

    public decimal CalculateTotalRevenue() =>
        _repository.GetAll()
            .Where(b => b.Status == BookingStatus.Active || b.Status == BookingStatus.Completed)
            .Sum(b => b.TotalPrice);

    public Dictionary<Guid, int> GetDeskPopularity() =>
        _repository.GetAll()
            .GroupBy(b => b.DeskId)
            .ToDictionary(g => g.Key, g => g.Count());
}
