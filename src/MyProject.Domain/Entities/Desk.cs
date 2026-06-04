namespace MyProject.Domain.Entities;

public class Desk
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public decimal PricePerHour { get; set; }

    public Desk() { }

    public Desk(string name, decimal pricePerHour)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Назва стола не може бути порожньою!");
            
        if (pricePerHour <= 0)
            throw new ArgumentException("Ціна має бути більшою за нуль!");

        Name = name;
        PricePerHour = pricePerHour;
    }
}
