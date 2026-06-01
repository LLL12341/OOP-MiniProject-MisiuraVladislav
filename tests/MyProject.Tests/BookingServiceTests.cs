using Moq;
using Xunit;
using MyProject.Application.Services;
using MyProject.Domain;
using MyProject.Domain.Entities;
using MyProject.Domain.Enums;
using MyProject.Domain.Interfaces;
using System;
using System.Collections.Generic;

namespace MyProject.Tests
{
    public class BookingServiceTests
    {
        private readonly Mock<IBookingRepository> _repositoryMock;
        private readonly BookingService _bookingService;

        public BookingServiceTests()
        {
            // Створюємо Мок-об'єкт для репозиторію
            _repositoryMock = new Mock<IBookingRepository>();
            
            // Передаємо мок у конструктор сервісу
            _bookingService = new BookingService(_repositoryMock.Object);
        }

        [Fact]
        public void CalculateTotalRevenue_ShouldSumOnlyActiveAndCompletedBookings()
        {
            // Arrange (Підготовка даних)
            var deskId = Guid.NewGuid();
            var bookings = new List<Booking>
            {
                new Booking(Guid.NewGuid(), "User1", DateTime.Now, 2, 200) { Status = BookingStatus.Active },
                new Booking(Guid.NewGuid(), "User2", DateTime.Now, 3, 300) { Status = BookingStatus.Completed },
                new Booking(Guid.NewGuid(), "User3", DateTime.Now, 1, 100) { Status = BookingStatus.Canceled } // Має ігноруватися
            };

            // Налаштовуємо мок, щоб метод GetAll() повертав наш список
            _repositoryMock.Setup(repo => repo.GetAll()).Returns(bookings);

            // Act (Виконання методу)
            decimal totalRevenue = _bookingService.CalculateTotalRevenue();

            // Assert (Перевірка результату: 200 + 300 = 500)
            Assert.Equal(500, totalRevenue);
        }

        [Fact]
        public void GetDeskPopularity_ShouldReturnCorrectCountOfBookingsPerDesk()
        {
            // Arrange
            var desk1 = Guid.NewGuid();
            var desk2 = Guid.NewGuid();
            var bookings = new List<Booking>
            {
                new Booking(desk1, "User1", DateTime.Now, 2, 200),
                new Booking(desk1, "User2", DateTime.Now, 1, 100),
                new Booking(desk2, "User3", DateTime.Now, 4, 400)
            };

            _repositoryMock.Setup(repo => repo.GetAll()).Returns(bookings);

            // Act
            var popularity = _bookingService.GetDeskPopularity();

            // Assert
            Assert.Equal(2, popularity[desk1]); // Стіл 1 бронювали двічі
            Assert.Equal(1, popularity[desk2]); // Стіл 2 бронювали один раз
        }
    }
}