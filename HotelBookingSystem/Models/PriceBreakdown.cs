using System;

namespace HotelsManager
{
    public class PriceBreakdown
    {
        public decimal BaseTotal { get; }
        public decimal TariffAdjustment { get; }
        public decimal DiscountAmount { get; }
        public decimal Total { get; }
        public int Nights { get; }
        public string TariffName { get; }
        public string DiscountName { get; }

        public PriceBreakdown(
            decimal baseTotal,
            decimal tariffAdjustment = 0m,
            decimal discountAmount = 0m,
            int nights = 0,
            string tariffName = "",
            string discountName = "")
        {
            if (baseTotal < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseTotal), "Базовая стоимость не может быть отрицательной.");
            }

            if (discountAmount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(discountAmount), "Скидка не может быть отрицательной.");
            }

            if (discountAmount > baseTotal + tariffAdjustment)
            {
                throw new ArgumentOutOfRangeException(nameof(discountAmount), "Скидка не может превышать стоимость проживания.");
            }

            if (nights < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nights), "Количество ночей не может быть отрицательным.");
            }

            BaseTotal = baseTotal;
            TariffAdjustment = tariffAdjustment;
            DiscountAmount = discountAmount;
            Nights = nights;
            TariffName = tariffName;
            DiscountName = discountName;
            Total = Math.Round(baseTotal + tariffAdjustment - discountAmount, 0, MidpointRounding.AwayFromZero);
        }
    }
}
