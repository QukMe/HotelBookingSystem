using System;
using System.Linq;

namespace HotelsManager.Tests
{
    public class BookingTests
    {
        private readonly IRoom _room = new StandardRoom("101");

        [Fact]
        public void Constructor_CreatesBookingWithCalculatedPrice()
        {
            var booking = new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());

            Assert.Equal(_room, booking.Room);
            Assert.Equal("Иван Петров", booking.GuestName);
            Assert.Equal(BookingStatus.Created, booking.Status);
            Assert.Equal(2, booking.Nights);
            Assert.Equal(360m, booking.Price.Total);
            Assert.False(booking.Room.IsAvailable);
        }

        [Fact]
        public void Constructor_TrimsContactDataAndPrefersEmail()
        {
            var booking = new Booking(
                _room,
                "  Иван Петров  ",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy(),
                guestEmail: "  ivan@example.com ",
                guestPhone: " +7 900 000-00-00 ");

            Assert.Equal("Иван Петров", booking.GuestName);
            Assert.Equal("ivan@example.com", booking.GuestEmail);
            Assert.Equal("+7 900 000-00-00", booking.GuestPhone);
            Assert.Equal("ivan@example.com", booking.Recipient);
        }

        [Fact]
        public void Constructor_UsesPhoneWhenEmailIsEmpty()
        {
            var booking = new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy(),
                guestPhone: "+7 900 000-00-00");

            Assert.Equal("+7 900 000-00-00", booking.Recipient);
        }

        [Fact]
        public void Constructor_RejectsInvalidArguments()
        {
            var checkIn = new DateTime(2026, 7, 1);
            var checkOut = new DateTime(2026, 7, 3);

            Assert.Throws<ArgumentNullException>(() => new Booking(
                null!, "Иван", checkIn, checkOut, new RegularPriceStrategy()));

            Assert.Throws<ArgumentException>(() => new Booking(
                _room, "  ", checkIn, checkOut, new RegularPriceStrategy()));

            Assert.Throws<ArgumentNullException>(() => new Booking(
                _room, "Иван", checkIn, checkOut, null!));

            Assert.Throws<ArgumentException>(() => new Booking(
                _room, "Иван", checkIn, checkIn, new RegularPriceStrategy()));
        }

        [Fact]
        public void Confirm_ChangesStatusAndKeepsRoomUnavailable()
        {
            var booking = new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());

            booking.Confirm();

            Assert.Equal(BookingStatus.Confirmed, booking.Status);
            Assert.False(booking.Room.IsAvailable);
        }

        [Fact]
        public void Cancel_CreatedBookingFreesRoom()
        {
            var booking = new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());

            booking.Cancel();

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            Assert.True(booking.Room.IsAvailable);
        }

        [Fact]
        public void Cancel_ConfirmedBookingFreesRoom()
        {
            var booking = new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());

            booking.Confirm();
            booking.Cancel();

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            Assert.True(booking.Room.IsAvailable);
        }

        [Fact]
        public void Confirm_RejectsAlreadyConfirmedOrCancelledBooking()
        {
            var confirmed = new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());
            confirmed.Confirm();

            Assert.Throws<InvalidOperationException>(confirmed.Confirm);

            var cancelled = new Booking(
                new StandardRoom("102"),
                "Пётр Иванов",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());
            cancelled.Cancel();

            Assert.Throws<InvalidOperationException>(cancelled.Confirm);
        }

        [Fact]
        public void Cancel_RejectsAlreadyCancelledBooking()
        {
            var booking = new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());
            booking.Cancel();

            Assert.Throws<InvalidOperationException>(booking.Cancel);
        }

        [Fact]
        public void BookingEvents_AreSentToAllChannels()
        {
            var log = new NotificationLog();
            var manager = new NotificationManager();
            manager.Subscribe(new EmailNotification(log));
            manager.Subscribe(new SMSNotification(log));
            manager.Subscribe(new PushNotification(log));

            var booking = new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy(),
                guestEmail: "ivan@example.com",
                notificationManager: manager);

            Assert.Equal(3, log.Entries.Count);
            Assert.All(log.Entries, entry => Assert.Equal(BookingEvent.Created, entry.Message.Event));
            Assert.Equal(
                new[] { NotificationType.Email, NotificationType.SMS, NotificationType.Push },
                log.Entries.Select(entry => entry.Channel));

            booking.Confirm();
            Assert.Equal(6, log.Entries.Count);
            Assert.All(
                log.Entries.Skip(3),
                entry => Assert.Equal(BookingEvent.Confirmed, entry.Message.Event));

            booking.Cancel();
            Assert.Equal(9, log.Entries.Count);
            Assert.All(
                log.Entries.Skip(6),
                entry => Assert.Equal(BookingEvent.Cancelled, entry.Message.Event));
        }

        [Fact]
        public void BookingNotification_ContainsGuestRoomAndTotal()
        {
            var log = new NotificationLog();
            var manager = new NotificationManager();
            manager.Subscribe(new EmailNotification(log));

            new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy(),
                guestEmail: "ivan@example.com",
                notificationManager: manager);

            var text = log.Entries[0].Message.Text;
            Assert.Contains("Иван Петров", text);
            Assert.Contains("101", text);
            Assert.Contains("360", text);
            Assert.Equal("ivan@example.com", log.Entries[0].Message.Recipient);
        }

        [Fact]
        public void BookingWithoutNotificationManager_DoesNotFail()
        {
            var booking = new Booking(
                _room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());

            booking.Confirm();
            booking.Cancel();

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
        }
    }
}
