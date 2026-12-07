using System;

namespace HotelsManager
{
    public class WeekendPriceStrategy : IPriceStrategy
    {
        private const decimal WeekendCoefficient = 1.15m;

        public string Name => "Выходной тариф";

        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            if (basePrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(basePrice), "Базовая цена не может быть отрицательной.");
            }

            if (days <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(days), "Количество ночей должно быть больше нуля.");
            }

            decimal total = 0m;

            for (int night = 0; night < days; night++)
            {
                var date = checkInDate.Date.AddDays(night);
                var coefficient = IsWeekendNight(date) ? WeekendCoefficient : 1m;
                total += basePrice * coefficient;
            }

            return total;
        }

        private static bool IsWeekendNight(DateTime date)
        {
            return date.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday;
        }
    }
}
