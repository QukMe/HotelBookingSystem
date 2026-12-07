using System;

namespace HotelsManager
{
    public class PricingService
    {
        public PriceBreakdown Calculate(
            IRoom room,
            DateTime checkIn,
            DateTime checkOut,
            IPriceStrategy priceStrategy,
            IDiscountStrategy discountStrategy,
            DateTime? bookingDate = null)
        {
            if (room is null)
            {
                throw new ArgumentNullException(nameof(room));
            }

            if (priceStrategy is null)
            {
                throw new ArgumentNullException(nameof(priceStrategy));
            }

            if (discountStrategy is null)
            {
                throw new ArgumentNullException(nameof(discountStrategy));
            }

            var nights = (checkOut.Date - checkIn.Date).Days;

            if (nights <= 0)
            {
                throw new ArgumentException("Дата выезда должна быть позже даты заезда.");
            }

            var baseTotal = room.BasePrice * nights;
            var tariffTotal = priceStrategy.CalculatePrice(room.BasePrice, nights, checkIn.Date);
            var tariffAdjustment = tariffTotal - baseTotal;
            var bookingDay = (bookingDate ?? DateTime.Today).Date;
            var discount = discountStrategy.CalculateDiscount(tariffTotal, nights, checkIn.Date, bookingDay);

            return new PriceBreakdown(
                baseTotal,
                tariffAdjustment,
                discount,
                nights,
                priceStrategy.Name,
                discountStrategy.Name);
        }
    }
}
