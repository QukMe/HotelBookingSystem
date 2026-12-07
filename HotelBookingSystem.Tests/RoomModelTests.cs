using System;
using System.Collections.Generic;

namespace HotelsManager.Tests
{
    public class RoomModelTests
    {
        [Fact]
        public void StandardRoom_ExposesExpectedValues()
        {
            var room = new StandardRoom("101");

            Assert.Equal(RoomType.Standard, room.Type);
            Assert.Equal(180m, room.BasePrice);
            Assert.Equal(2, room.Capacity);
            Assert.Contains("Стандартный", room.GetDescription());
            Assert.Contains("101", room.GetDescription());
            Assert.True(room.IsAvailable);
        }

        [Fact]
        public void DeluxeRoom_ExposesExpectedValues()
        {
            var room = new DeluxeRoom("201");

            Assert.Equal(RoomType.Deluxe, room.Type);
            Assert.Equal(280m, room.BasePrice);
            Assert.Equal(3, room.Capacity);
            Assert.Contains("делюкс", room.GetDescription());
            Assert.Contains("201", room.GetDescription());
        }

        [Fact]
        public void Suite_ExposesExpectedValues()
        {
            var room = new Suite("301");

            Assert.Equal(RoomType.Suite, room.Type);
            Assert.Equal(450m, room.BasePrice);
            Assert.Equal(4, room.Capacity);
            Assert.Contains("Люкс", room.GetDescription());
            Assert.Contains("301", room.GetDescription());
        }

        [Fact]
        public void FamilyRoom_ExposesExpectedValues()
        {
            var room = new FamilyRoom("401");

            Assert.Equal(RoomType.Family, room.Type);
            Assert.Equal(320m, room.BasePrice);
            Assert.Equal(5, room.Capacity);
            Assert.Contains("Семейный", room.GetDescription());
            Assert.Contains("401", room.GetDescription());
        }

        [Fact]
        public void RoomsWithDifferentNumbers_AreDistinct()
        {
            IRoom first = new StandardRoom("101");
            IRoom second = new StandardRoom("102");

            Assert.NotEqual(first.RoomNumber, second.RoomNumber);
            Assert.Equal(RoomType.Standard, first.Type);
            Assert.Equal(RoomType.Standard, second.Type);
        }

        [Theory]
        [InlineData(1, 180)]
        [InlineData(2, 360)]
        [InlineData(7, 1260)]
        public void CalculateTotalPrice_MultipliesBasePriceByNights(int nights, decimal expected)
        {
            var room = new StandardRoom("101");

            Assert.Equal(expected, room.CalculateTotalPrice(nights));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void CalculateTotalPrice_RejectsNonPositiveNights(int nights)
        {
            var room = new StandardRoom("101");

            Assert.Throws<ArgumentOutOfRangeException>(() => room.CalculateTotalPrice(nights));
        }

        [Theory]
        [InlineData(RoomType.Standard, "Стандарт")]
        [InlineData(RoomType.Deluxe, "Делюкс")]
        [InlineData(RoomType.Suite, "Люкс")]
        [InlineData(RoomType.Family, "Семейный")]
        public void GetDisplayName_ReturnsRussianName(RoomType type, string expected)
        {
            Assert.Equal(expected, type.GetDisplayName());
        }

        [Fact]
        public void PriceBreakdown_CalculatesTotal()
        {
            var breakdown = new PriceBreakdown(5000m, 1000m, 600m);

            Assert.Equal(5000m, breakdown.BaseTotal);
            Assert.Equal(1000m, breakdown.TariffAdjustment);
            Assert.Equal(600m, breakdown.DiscountAmount);
            Assert.Equal(5400m, breakdown.Total);
        }

        [Fact]
        public void PriceBreakdown_RoundsTotalToWholeRubles()
        {
            var breakdown = new PriceBreakdown(1000.50m);

            Assert.Equal(1001m, breakdown.Total);
        }

        [Fact]
        public void PriceBreakdown_RejectsDiscountAboveTotal()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PriceBreakdown(1000m, 0m, 1001m));
        }

        [Fact]
        public void SearchCriteria_IsEmptyByDefault()
        {
            var criteria = new SearchCriteria();

            Assert.True(criteria.IsEmpty);
            Assert.False(criteria.HasDateRange);
        }

        [Fact]
        public void SearchCriteria_WithFilterIsNotEmpty()
        {
            var criteria = new SearchCriteria { Type = RoomType.Family, MinCapacity = 4 };

            Assert.False(criteria.IsEmpty);
        }

        [Fact]
        public void SearchCriteria_HasDateRangeOnlyWhenBothDatesAreSet()
        {
            var criteria = new SearchCriteria { CheckIn = new DateTime(2026, 7, 1) };
            Assert.False(criteria.HasDateRange);

            criteria.CheckOut = new DateTime(2026, 7, 5);
            Assert.True(criteria.HasDateRange);
        }
    }
}
