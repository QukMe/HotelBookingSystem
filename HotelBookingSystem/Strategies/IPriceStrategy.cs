using System;

namespace HotelsManager
{
    public interface IPriceStrategy
    {
        string Name { get; }

        decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate);
    }
}
