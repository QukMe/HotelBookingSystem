using System;

namespace HotelsManager.Tests
{
    public class PricingStrategyTests
    {
        private readonly PricingService _pricing = new PricingService();
        private readonly IRoom _standard = new StandardRoom("101");

        [Fact]
        public void RegularStrategy_ChargesBasePriceForEveryNight()
        {
            var strategy = new RegularPriceStrategy();

            var price = strategy.CalculatePrice(180m, 3, new DateTime(2026, 7, 1));

            Assert.Equal(540m, price);
            Assert.Equal("Обычный тариф", strategy.Name);
        }

        [Fact]
        public void SeasonalStrategy_AddsTwentyPercentInSummer()
        {
            var strategy = new SeasonalPriceStrategy();

            var price = strategy.CalculatePrice(180m, 2, new DateTime(2026, 7, 1));

            Assert.Equal(432m, price);
        }

        [Fact]
        public void SeasonalStrategy_UsesBasePriceOutsideHighSeason()
        {
            var strategy = new SeasonalPriceStrategy();

            var price = strategy.CalculatePrice(180m, 2, new DateTime(2026, 1, 10));

            Assert.Equal(360m, price);
        }

        [Fact]
        public void SeasonalStrategy_AddsSurchargeForHolidays()
        {
            var strategy = new SeasonalPriceStrategy();

            var price = strategy.CalculatePrice(180m, 1, new DateTime(2026, 1, 1));

            Assert.Equal(216m, price);
        }

        [Fact]
        public void WeekendStrategy_AddsSurchargeForFridayAndSaturdayNights()
        {
            var strategy = new WeekendPriceStrategy();

            var price = strategy.CalculatePrice(180m, 2, new DateTime(2026, 7, 3));

            Assert.Equal(414m, price);
            Assert.Equal("Выходной тариф", strategy.Name);
        }

        [Fact]
        public void WeekendStrategy_ChargesOnlyWeekendNights()
        {
            var strategy = new WeekendPriceStrategy();

            var price = strategy.CalculatePrice(180m, 3, new DateTime(2026, 7, 3));

            Assert.Equal(594m, price);
        }

        [Fact]
        public void WeekendStrategy_DoesNotSurchargeWeekdays()
        {
            var strategy = new WeekendPriceStrategy();

            var price = strategy.CalculatePrice(180m, 2, new DateTime(2026, 7, 5));

            Assert.Equal(360m, price);
        }

        [Fact]
        public void LongStayDiscount_IsZeroBelowSevenNights()
        {
            var strategy = new LongStayDiscountStrategy();

            Assert.Equal(0m, strategy.CalculateDiscount(1260m, 6, DateTime.Today, DateTime.Today));
        }

        [Fact]
        public void LongStayDiscount_IsTenPercentFromSevenToThirteenNights()
        {
            var strategy = new LongStayDiscountStrategy();

            Assert.Equal(126m, strategy.CalculateDiscount(1260m, 7, DateTime.Today, DateTime.Today));
            Assert.Equal(234m, strategy.CalculateDiscount(2340m, 13, DateTime.Today, DateTime.Today));
        }

        [Fact]
        public void LongStayDiscount_IsFifteenPercentFromFourteenNights()
        {
            var strategy = new LongStayDiscountStrategy();

            Assert.Equal(378m, strategy.CalculateDiscount(2520m, 14, DateTime.Today, DateTime.Today));
        }

        [Fact]
        public void EarlyBookingDiscount_RequiresThirtyDays()
        {
            var strategy = new EarlyBookingDiscountStrategy();

            var discount = strategy.CalculateDiscount(
                10000m,
                2,
                new DateTime(2026, 7, 1),
                new DateTime(2026, 6, 1));

            Assert.Equal(700m, discount);
        }

        [Fact]
        public void EarlyBookingDiscount_IsZeroTwentyNineDaysBeforeCheckIn()
        {
            var strategy = new EarlyBookingDiscountStrategy();

            var discount = strategy.CalculateDiscount(
                10000m,
                2,
                new DateTime(2026, 7, 1),
                new DateTime(2026, 6, 2));

            Assert.Equal(0m, discount);
        }

        [Fact]
        public void NoDiscount_ReturnsZero()
        {
            var strategy = new NoDiscountStrategy();

            Assert.Equal(0m, strategy.CalculateDiscount(10000m, 3, DateTime.Today, DateTime.Today));
            Assert.Equal("Без скидки", strategy.Name);
        }

        [Fact]
        public void PricingService_CalculatesBaseAndTariffAdjustment()
        {
            var breakdown = _pricing.Calculate(
                _standard,
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy(),
                new NoDiscountStrategy(),
                new DateTime(2026, 6, 1));

            Assert.Equal(360m, breakdown.BaseTotal);
            Assert.Equal(0m, breakdown.TariffAdjustment);
            Assert.Equal(0m, breakdown.DiscountAmount);
            Assert.Equal(360m, breakdown.Total);
            Assert.Equal(2, breakdown.Nights);
            Assert.Equal("Обычный тариф", breakdown.TariffName);
            Assert.Equal("Без скидки", breakdown.DiscountName);
        }

        [Fact]
        public void PricingService_CombinesSeasonalTariffAndLongStayDiscount()
        {
            var breakdown = _pricing.Calculate(
                _standard,
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 8),
                new SeasonalPriceStrategy(),
                new LongStayDiscountStrategy(),
                new DateTime(2026, 6, 1));

            Assert.Equal(1260m, breakdown.BaseTotal);
            Assert.Equal(252m, breakdown.TariffAdjustment);
            Assert.Equal(151.2m, breakdown.DiscountAmount);
            Assert.Equal(1361m, breakdown.Total);
            Assert.Equal(7, breakdown.Nights);
        }

        [Fact]
        public void PricingService_AppliesEarlyBookingDiscount()
        {
            var breakdown = _pricing.Calculate(
                _standard,
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy(),
                new EarlyBookingDiscountStrategy(),
                new DateTime(2026, 6, 1));

            Assert.Equal(25.2m, breakdown.DiscountAmount);
            Assert.Equal(335m, breakdown.Total);
        }

        [Fact]
        public void PricingService_RejectsSameOrReversedDates()
        {
            var checkIn = new DateTime(2026, 7, 1);

            Assert.Throws<ArgumentException>(() => _pricing.Calculate(
                _standard, checkIn, checkIn, new RegularPriceStrategy(), new NoDiscountStrategy()));

            Assert.Throws<ArgumentException>(() => _pricing.Calculate(
                _standard, checkIn, checkIn.AddDays(-1), new RegularPriceStrategy(), new NoDiscountStrategy()));
        }

        [Fact]
        public void PricingService_RejectsNullDependencies()
        {
            var checkIn = new DateTime(2026, 7, 1);
            var checkOut = new DateTime(2026, 7, 3);

            Assert.Throws<ArgumentNullException>(() => _pricing.Calculate(
                null!, checkIn, checkOut, new RegularPriceStrategy(), new NoDiscountStrategy()));

            Assert.Throws<ArgumentNullException>(() => _pricing.Calculate(
                _standard, checkIn, checkOut, null!, new NoDiscountStrategy()));

            Assert.Throws<ArgumentNullException>(() => _pricing.Calculate(
                _standard, checkIn, checkOut, new RegularPriceStrategy(), null!));
        }
    }
}
