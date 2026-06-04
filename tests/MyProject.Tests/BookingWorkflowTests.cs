using MyProject.Application.Services;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;
using MyProject.Domain.Strategies;
using MyProject.Infrastructure.Repositories;

namespace MyProject.Tests;

public class BookingWorkflowTests
{
    [Fact]
    public void MakeBooking_WithInvalidHours_ReturnsFailure()
    {
        IBookingRepository repository = new InMemoryBookingRepository();
        var desk = new Desk("Focus desk", 100m);
        repository.AddDesk(desk);
        var service = new BookingService(repository);

        var result = service.MakeBooking(desk.Id, "User", DateTime.Today, 0, new StandardPriceStrategy());

        Assert.False(result.IsSuccess);
        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void MakeBooking_WithStudentDiscount_SavesDiscountedBooking()
    {
        IBookingRepository repository = new InMemoryBookingRepository();
        var desk = new Desk("Focus desk", 100m);
        repository.AddDesk(desk);
        var service = new BookingService(repository);

        var result = service.MakeBooking(desk.Id, "Student", DateTime.Today, 2, new StudentDiscountStrategy());

        Assert.True(result.IsSuccess);
        var booking = Assert.Single(repository.GetAll());
        Assert.Equal(160m, booking.TotalPrice);
    }

    [Fact]
    public void MakeBooking_WhenDeskAlreadyBookedForDate_ReturnsFailure()
    {
        IBookingRepository repository = new InMemoryBookingRepository();
        var desk = new Desk("Focus desk", 100m);
        repository.AddDesk(desk);
        var service = new BookingService(repository);

        var firstResult = service.MakeBooking(desk.Id, "First user", DateTime.Today, 1, new StandardPriceStrategy());
        var duplicateResult = service.MakeBooking(desk.Id, "Second user", DateTime.Today, 1, new StandardPriceStrategy());

        Assert.True(firstResult.IsSuccess);
        Assert.False(duplicateResult.IsSuccess);
        Assert.Single(repository.GetAll());
    }
}
