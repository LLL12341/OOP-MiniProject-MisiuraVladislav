using System;
using MyProject.Domain.Enums;

namespace MyProject.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DeskId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    
    // Нові поля для другої ітерації
    public int Hours { get; set; } = 1; 
    public decimal TotalPrice { get; set; } 
    public BookingStatus Status { get; set; } = BookingStatus.Active;

    // Порожній конструктор обов'язковий для читання з JSON
    public Booking() { }

    public Booking(Guid deskId, string userName, DateTime date, int hours, decimal totalPrice)
    {
        DeskId = deskId;
        UserName = userName;
        Date = date;
        Hours = hours;
        TotalPrice = totalPrice;
    }

    // Бізнес-правило: скасування бронювання
    public void Cancel()
    {
        if (Date < DateTime.Today)
            throw new InvalidOperationException("Неможливо скасувати бронювання на минулу дату.");
            
        Status = BookingStatus.Cancelled;
    }
}