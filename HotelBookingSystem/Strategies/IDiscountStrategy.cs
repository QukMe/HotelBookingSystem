using System;

namespace HotelsManager
{
    public interface IDiscountStrategy
    {
        string Name { get; }

        decimal CalculateDiscount(decimal amount, int nights, DateTime checkInDate, DateTime bookingDate);
    }
}
