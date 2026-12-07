using System;
using System.Linq;

namespace HotelsManager.Tests
{
    public class DemoDataTests
    {
        [Fact]
        public void Seed_CreatesRoomsOfEveryType()
        {
            var (hotel, _, _) = CreateServices();

            DemoData.Seed(hotel, CreateBookingService(hotel), new RoomFactory());

            Assert.Equal(12, hotel.Rooms.Count);
            Assert.Equal(4, hotel.GetRoomStatistics()[RoomType.Standard]);
            Assert.Equal(3, hotel.GetRoomStatistics()[RoomType.Deluxe]);
            Assert.Equal(2, hotel.GetRoomStatistics()[RoomType.Suite]);
            Assert.Equal(3, hotel.GetRoomStatistics()[RoomType.Family]);
        }

        [Fact]
        public void Seed_CreatesThreeActiveBookings()
        {
            var (hotel, _, _) = CreateServices();

            DemoData.Seed(hotel, CreateBookingService(hotel), new RoomFactory());

            Assert.Equal(3, hotel.Bookings.Count);
            Assert.Equal(3, hotel.ActiveBookingCount);
            Assert.Equal(2, hotel.Bookings.Count(booking => booking.Status == BookingStatus.Confirmed));
            Assert.Equal(1, hotel.Bookings.Count(booking => booking.Status == BookingStatus.Created));
        }

        [Fact]
        public void Seed_ProducesNotificationHistory()
        {
            var (hotel, log, _) = CreateServices();
            var service = CreateBookingService(hotel);

            DemoData.Seed(hotel, service, new RoomFactory());

            Assert.Equal(15, log.Entries.Count);
        }

        [Fact]
        public void Seed_IsIdempotent()
        {
            var (hotel, _, _) = CreateServices();
            var service = CreateBookingService(hotel);

            DemoData.Seed(hotel, service, new RoomFactory());
            DemoData.Seed(hotel, service, new RoomFactory());

            Assert.Equal(12, hotel.Rooms.Count);
            Assert.Equal(3, hotel.Bookings.Count);
        }

        [Fact]
        public void Seed_RejectsNullArguments()
        {
            var (hotel, _, _) = CreateServices();
            var service = CreateBookingService(hotel);

            Assert.Throws<ArgumentNullException>(() => DemoData.Seed(null!, service, new RoomFactory()));
            Assert.Throws<ArgumentNullException>(() => DemoData.Seed(hotel, null!, new RoomFactory()));
            Assert.Throws<ArgumentNullException>(() => DemoData.Seed(hotel, service, null!));
        }

        private static (HotelManager Hotel, NotificationLog Log, NotificationManager Manager) CreateServices()
        {
            var log = new NotificationLog();
            var manager = new NotificationManager();
            manager.Subscribe(new EmailNotification(log));
            manager.Subscribe(new SMSNotification(log));
            manager.Subscribe(new PushNotification(log));

            var hotel = new HotelManager(manager);
            return (hotel, log, manager);
        }

        private static BookingService CreateBookingService(HotelManager hotel)
        {
            return new BookingService(hotel, new PricingService());
        }
    }
}
