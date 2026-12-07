using System;

namespace HotelsManager
{
    public class LongStayDiscountStrategy : IDiscountStrategy
    {
        private const int MinimumNights = 7;
        private const int MaximumDiscountNights = 14;

        public string Name => "Скидка за длительное проживание";

        public decimal CalculateDiscount(decimal amount, int nights, DateTime checkInDate, DateTime bookingDate)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Стоимость не может быть отрицательной.");
            }

            if (nights <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nights), "Количество ночей должно быть больше нуля.");
            }

            if (nights < MinimumNights)
            {
                return 0m;
            }

            var rate = nights >= MaximumDiscountNights ? 0.15m : 0.10m;
            return amount * rate;
        }
    }
}
