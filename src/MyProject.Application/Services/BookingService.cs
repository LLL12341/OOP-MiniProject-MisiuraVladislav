using MyProject.Domain.Common;
using MyProject.Domain.Entities;
using MyProject.Domain.Enums;
using MyProject.Domain.Interfaces;
using MyProject.Domain.Strategies;

namespace MyProject.Application.Services;

/// <summary>
/// Coordinates booking use cases and analytics over an abstract booking repository.
/// </summary>
public class BookingService
{
    private readonly IBookingRepository _repository;

    public BookingService(IBookingRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Creates a booking when the desk exists, the date is free, and the duration is valid.
    /// </summary>
    public Result MakeBooking(Guid deskId, string userName, DateTime date, int hours, IPriceCalculationStrategy priceStrategy)
    {
        if (hours <= 0)
        {
            return Result.Failure("Duration must be greater than 0.");
        }

        var desk = _repository.GetAllDesks().FirstOrDefault(d => d.Id == deskId);
        if (desk == null)
        {
            return Result.Failure("Desk was not found.");
        }

        var isBooked = _repository.GetAll()
            .Any(b => b.DeskId == deskId && b.Date.Date == date.Date && b.Status == BookingStatus.Active);

        if (isBooked)
        {
            return Result.Failure("Desk is already booked for this date.");
        }

        var totalPrice = priceStrategy.CalculatePrice(desk.PricePerHour, hours);
        var booking = new Booking(deskId, userName, date, hours, totalPrice);
        _repository.Save(booking);

        return Result.Success();
    }

    /// <summary>
    /// Cancels an existing booking when domain rules allow it.
    /// </summary>
    public Result CancelBooking(Guid bookingId)
    {
        var booking = _repository.GetAll().FirstOrDefault(b => b.Id == bookingId);
        if (booking == null)
        {
            return Result.Failure("Booking was not found.");
        }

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

    /// <summary>
    /// Returns only bookings that are still active.
    /// </summary>
    public IEnumerable<Booking> GetActiveBookings() =>
        _repository.GetAll().Where(b => b.Status == BookingStatus.Active);

    /// <summary>
    /// Performs a case-insensitive search by customer name.
    /// </summary>
    public IEnumerable<Booking> GetBookingsByUser(string userName) =>
        _repository.GetAll().Where(b => b.UserName.Contains(userName, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Calculates revenue from bookings that should be counted financially.
    /// </summary>
    public decimal CalculateTotalRevenue() =>
        _repository.GetAll()
            .Where(b => b.Status == BookingStatus.Active || b.Status == BookingStatus.Completed)
            .Sum(b => b.TotalPrice);

    /// <summary>
    /// Counts bookings per desk identifier.
    /// </summary>
    public Dictionary<Guid, int> GetDeskPopularity() =>
        _repository.GetAll()
            .GroupBy(b => b.DeskId)
            .ToDictionary(g => g.Key, g => g.Count());
}
