using System;

namespace HotelsManager
{
    public class NoDiscountStrategy : IDiscountStrategy
    {
        public string Name => "Без скидки";

        public decimal CalculateDiscount(decimal amount, int nights, DateTime checkInDate, DateTime bookingDate)
        {
            Validate(amount, nights);
            return 0m;
        }

        private static void Validate(decimal amount, int nights)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Стоимость не может быть отрицательной.");
            }

            if (nights <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nights), "Количество ночей должно быть больше нуля.");
            }
        }
    }
}
