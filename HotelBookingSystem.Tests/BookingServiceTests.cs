using System;
using System.Linq;

namespace HotelsManager.Tests
{
    public class BookingServiceTests
    {
        private readonly NotificationLog _log;
        private readonly NotificationManager _notificationManager;
        private readonly HotelManager _hotel;
        private readonly BookingService _service;

        public BookingServiceTests()
        {
            _log = new NotificationLog();
            _notificationManager = new NotificationManager();
            _notificationManager.Subscribe(new EmailNotification(_log));
            _notificationManager.Subscribe(new SMSNotification(_log));
            _notificationManager.Subscribe(new PushNotification(_log));

            _hotel = new HotelManager(_notificationManager);
            _hotel.AddRoom(new StandardRoom("101"));
            _hotel.AddRoom(new DeluxeRoom("201"));

            _service = new BookingService(_hotel, new PricingService());
        }

        [Fact]
        public void CreateBooking_AddsBookingAndSendsNotifications()
        {
            var booking = _service.CreateBooking(
                _hotel.Rooms[0],
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy(),
                guestEmail: "ivan@example.com");

            Assert.Single(_hotel.Bookings);
            Assert.Equal(BookingStatus.Created, booking.Status);
            Assert.False(booking.Room.IsAvailable);
            Assert.Equal(3, _log.Entries.Count);
            Assert.All(_log.Entries, entry => Assert.Equal(BookingEvent.Created, entry.Message.Event));
        }

        [Fact]
        public void CreateBooking_AppliesDiscount()
        {
            var booking = _service.CreateBooking(
                _hotel.Rooms[0],
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 8),
                new RegularPriceStrategy(),
                new LongStayDiscountStrategy());

            Assert.Equal(1260m, booking.Price.BaseTotal);
            Assert.Equal(126m, booking.Price.DiscountAmount);
            Assert.Equal(1134m, booking.Price.Total);
        }

        [Fact]
        public void CreateBooking_RejectsForeignRoom()
        {
            var foreignRoom = new StandardRoom("999");

            Assert.Throws<InvalidOperationException>(() => _service.CreateBooking(
                foreignRoom,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy()));
        }

        [Fact]
        public void CreateBooking_RejectsOverlappingDates()
        {
            _service.CreateBooking(
                _hotel.Rooms[0],
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());

            Assert.Throws<InvalidOperationException>(() => _service.CreateBooking(
                _hotel.Rooms[0],
                "Пётр Иванов",
                new DateTime(2026, 7, 2),
                new DateTime(2026, 7, 4),
                new RegularPriceStrategy()));

            Assert.Single(_hotel.Bookings);
        }

        [Fact]
        public void CreateBooking_RejectsInvalidArguments()
        {
            Assert.Throws<ArgumentNullException>(() => _service.CreateBooking(
                null!,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy()));

            Assert.Throws<ArgumentNullException>(() => _service.CreateBooking(
                _hotel.Rooms[0],
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                null!));
        }

        [Fact]
        public void ConfirmAndCancel_ChangeBookingStatusAndNotify()
        {
            var booking = _service.CreateBooking(
                _hotel.Rooms[0],
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());

            _service.Confirm(booking);
            Assert.Equal(BookingStatus.Confirmed, booking.Status);
            Assert.Equal(6, _log.Entries.Count);

            _service.Cancel(booking);
            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            Assert.True(booking.Room.IsAvailable);
            Assert.Equal(9, _log.Entries.Count);
        }

        [Fact]
        public void ConfirmAndCancel_RejectForeignBooking()
        {
            var foreignRoom = new StandardRoom("999");
            var foreignBooking = new Booking(
                foreignRoom,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());

            Assert.Throws<ArgumentNullException>(() => _service.Confirm(null!));
            Assert.Throws<ArgumentNullException>(() => _service.Cancel(null!));
            Assert.Throws<InvalidOperationException>(() => _service.Confirm(foreignBooking));
            Assert.Throws<InvalidOperationException>(() => _service.Cancel(foreignBooking));
        }

        [Fact]
        public void SearchAvailableRooms_DelegatesToHotelManager()
        {
            var booking = _service.CreateBooking(
                _hotel.Rooms[0],
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());
            booking.Cancel();

            var rooms = _service.SearchAvailableRooms(new SearchCriteria
            {
                Type = RoomType.Deluxe
            });

            var room = Assert.Single(rooms);
            Assert.Equal("201", room.RoomNumber);
        }
    }
}
