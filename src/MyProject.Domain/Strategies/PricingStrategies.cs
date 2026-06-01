namespace MyProject.Domain.Strategies;

// Загальний інтерфейс для всіх тарифів
public interface IPriceCalculationStrategy
{
    decimal CalculatePrice(decimal baseHourlyRate, int hours);
}

// Стандартний тариф (повна ціна)
public class StandardPriceStrategy : IPriceCalculationStrategy
{
    public decimal CalculatePrice(decimal baseHourlyRate, int hours)
    {
        return baseHourlyRate * hours;
    }
}

// Студентський тариф (знижка 20%)
public class StudentDiscountStrategy : IPriceCalculationStrategy
{
    public decimal CalculatePrice(decimal baseHourlyRate, int hours)
    {
        return (baseHourlyRate * hours) * 0.8m;
    }
}