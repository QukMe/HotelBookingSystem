using System;

namespace HotelsManager
{
    public class EarlyBookingDiscountStrategy : IDiscountStrategy
    {
        private const int MinimumDaysBeforeCheckIn = 30;

        public string Name => "Скидка за раннее бронирование";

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

            var daysBeforeCheckIn = (checkInDate.Date - bookingDate.Date).TotalDays;

            if (daysBeforeCheckIn < MinimumDaysBeforeCheckIn)
            {
                return 0m;
            }

            return amount * 0.07m;
        }
    }
}
