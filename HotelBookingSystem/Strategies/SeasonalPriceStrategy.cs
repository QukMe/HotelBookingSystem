using System;

namespace HotelsManager
{
    public class SeasonalPriceStrategy : IPriceStrategy
    {
        private const decimal HighSeasonCoefficient = 1.20m;

        public string Name => "Сезонный тариф";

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
                var coefficient = IsHighSeason(date) || IsHoliday(date) ? HighSeasonCoefficient : 1m;
                total += basePrice * coefficient;
            }

            return total;
        }

        private static bool IsHighSeason(DateTime date)
        {
            return date.Month is 6 or 7 or 8;
        }

        private static bool IsHoliday(DateTime date)
        {
            if (date.Month == 1 && date.Day <= 8)
            {
                return true;
            }

            if (date.Month == 12 && date.Day == 31)
            {
                return true;
            }

            if (date.Month == 2 && date.Day == 23)
            {
                return true;
            }

            if (date.Month == 3 && date.Day == 8)
            {
                return true;
            }

            if (date.Month == 5 && (date.Day is 1 or 2 or 3 or 9))
            {
                return true;
            }

            return false;
        }
    }
}
