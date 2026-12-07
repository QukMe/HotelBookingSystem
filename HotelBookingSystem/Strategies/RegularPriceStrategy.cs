using System;

namespace HotelsManager
{
    public class RegularPriceStrategy : IPriceStrategy
    {
        public string Name => "Обычный тариф";

        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            Validate(basePrice, days);
            return basePrice * days;
        }

        private static void Validate(decimal basePrice, int days)
        {
            if (basePrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(basePrice), "Базовая цена не может быть отрицательной.");
            }

            if (days <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(days), "Количество ночей должно быть больше нуля.");
            }
        }
    }
}
