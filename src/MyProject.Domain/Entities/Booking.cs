namespace MyProject.Domain.Entities;

public class Booking
{
    public Guid Id { get; private set; }
    public Guid DeskId { get; private set; }
    public string UserName { get; private set; }
    public DateTime Date { get; private set; }

    public Booking(Guid deskId, string userName, DateTime date)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("Ім'я користувача обов'язкове.");
            
        if (date.Date < DateTime.Now.Date)
            throw new ArgumentException("Не можна бронювати на минулі дати!");

        Id = Guid.NewGuid();
        DeskId = deskId;
        UserName = userName;
        Date = date.Date;
    }
}