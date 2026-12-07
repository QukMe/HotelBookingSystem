using System;
using System.Linq;

namespace HotelsManager
{
    public static class DemoData
    {
        public static void Seed(HotelManager hotelManager, BookingService bookingService, RoomFactory roomFactory)
        {
            if (hotelManager is null)
            {
                throw new ArgumentNullException(nameof(hotelManager));
            }

            if (bookingService is null)
            {
                throw new ArgumentNullException(nameof(bookingService));
            }

            if (roomFactory is null)
            {
                throw new ArgumentNullException(nameof(roomFactory));
            }

            if (hotelManager.Rooms.Count > 0)
            {
                return;
            }

            foreach (var room in new[]
            {
                roomFactory.CreateStandardRoom("101"),
                roomFactory.CreateStandardRoom("102"),
                roomFactory.CreateStandardRoom("103"),
                roomFactory.CreateStandardRoom("104"),
                roomFactory.CreateDeluxeRoom("201"),
                roomFactory.CreateDeluxeRoom("202"),
                roomFactory.CreateDeluxeRoom("203"),
                roomFactory.CreateSuite("301"),
                roomFactory.CreateSuite("302"),
                roomFactory.CreateFamilyRoom("401"),
                roomFactory.CreateFamilyRoom("402"),
                roomFactory.CreateFamilyRoom("403")
            })
            {
                hotelManager.AddRoom(room);
            }

            var today = DateTime.Today;

            var anna = bookingService.CreateBooking(
                FindRoom(hotelManager, "101"),
                "Анна Смирнова",
                today.AddDays(2),
                today.AddDays(5),
                new RegularPriceStrategy(),
                new NoDiscountStrategy(),
                "anna@example.com",
                "+375 29 100-10-10");
            anna.Confirm();

            bookingService.CreateBooking(
                FindRoom(hotelManager, "201"),
                "Павел Орлов",
                today.AddDays(7),
                today.AddDays(10),
                new SeasonalPriceStrategy(),
                new NoDiscountStrategy(),
                "pavel@example.com",
                "+375 29 200-20-20");

            var maria = bookingService.CreateBooking(
                FindRoom(hotelManager, "401"),
                "Мария Волкова",
                today.AddDays(10),
                today.AddDays(17),
                new WeekendPriceStrategy(),
                new LongStayDiscountStrategy(),
                "maria@example.com",
                "+375 29 300-30-30");
            maria.Confirm();
        }

        private static IRoom FindRoom(HotelManager hotelManager, string roomNumber)
        {
            return hotelManager.Rooms.Single(room => room.RoomNumber == roomNumber);
        }
    }
}
