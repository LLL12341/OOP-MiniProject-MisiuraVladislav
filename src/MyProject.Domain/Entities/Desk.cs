namespace MyProject.Domain.Entities;

public class Desk
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal PricePerHour { get; private set; }

    public Desk(string name, decimal pricePerHour)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Назва стола не може бути порожньою!");
            
        if (pricePerHour <= 0)
            throw new ArgumentException("Ціна має бути більшою за нуль!");

        Id = Guid.NewGuid();
        Name = name;
        PricePerHour = pricePerHour;
    }
}