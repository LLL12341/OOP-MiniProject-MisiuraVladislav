namespace MyProject.Domain.Enums;

public enum BookingStatus
{
    Active,
    Cancelled,
    Canceled = Cancelled,
    Completed
}
