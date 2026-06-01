using System.Collections.Generic;
using MyProject.Domain.Entities;

namespace MyProject.Domain.Interfaces;

public interface IBookingRepository
{
    void Save(Booking booking);
    void Update(Booking booking); // Новий метод для збереження змін
    List<Booking> GetAll();
    List<Desk> GetAllDesks();
    void AddDesk(Desk desk);
}