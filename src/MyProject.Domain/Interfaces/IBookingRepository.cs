using MyProject.Domain.Entities;

namespace MyProject.Domain.Interfaces;

public interface IBookingRepository
{
    void Save(Booking booking);
    List<Booking> GetAll();
    List<Desk> GetAllDesks();
    void AddDesk(Desk desk);
}