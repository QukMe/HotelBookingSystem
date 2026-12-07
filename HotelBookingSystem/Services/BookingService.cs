using System;
using System.Collections.Generic;

namespace HotelsManager
{
    public class BookingService
    {
        private readonly HotelManager _hotelManager;
        private readonly PricingService _pricingService;

        public BookingService(HotelManager hotelManager, PricingService pricingService)
        {
            _hotelManager = hotelManager ?? throw new ArgumentNullException(nameof(hotelManager));
            _pricingService = pricingService ?? throw new ArgumentNullException(nameof(pricingService));
        }

        public Booking CreateBooking(
            IRoom room,
            string guestName,
            DateTime checkIn,
            DateTime checkOut,
            IPriceStrategy priceStrategy,
            IDiscountStrategy? discountStrategy = null,
            string guestEmail = "",
            string guestPhone = "",
            DateTime? bookingDate = null)
        {
            if (room is null)
            {
                throw new ArgumentNullException(nameof(room));
            }

            if (!_hotelManager.Rooms.Contains(room))
            {
                throw new InvalidOperationException($"Номер {room.RoomNumber} не принадлежит этому отелю.");
            }

            if (!_hotelManager.IsRoomAvailableFor(room, checkIn, checkOut))
            {
                throw new InvalidOperationException("Номер занят на выбранные даты.");
            }

            var booking = new Booking(
                room,
                guestName,
                checkIn,
                checkOut,
                priceStrategy,
                discountStrategy,
                guestEmail,
                guestPhone,
                _hotelManager.NotificationManager,
                bookingDate,
                _pricingService);

            _hotelManager.AddBooking(booking);
            return booking;
        }

        public void Confirm(Booking booking)
        {
            EnsureBookingBelongsToHotel(booking);
            booking.Confirm();
        }

        public void Cancel(Booking booking)
        {
            EnsureBookingBelongsToHotel(booking);
            booking.Cancel();
        }

        public List<IRoom> SearchAvailableRooms(SearchCriteria criteria)
        {
            return _hotelManager.Search(criteria);
        }

        private void EnsureBookingBelongsToHotel(Booking booking)
        {
            if (booking is null)
            {
                throw new ArgumentNullException(nameof(booking));
            }

            if (!_hotelManager.Bookings.Contains(booking))
            {
                throw new InvalidOperationException("Эта бронь не принадлежит этому отелю.");
            }
        }
    }
}
