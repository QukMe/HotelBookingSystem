using System;

namespace HotelsManager
{
    public class Booking
    {
        private readonly NotificationManager? _notificationManager;

        public IRoom Room { get; }
        public string GuestName { get; }
        public string GuestEmail { get; }
        public string GuestPhone { get; }
        public DateTime CheckIn { get; }
        public DateTime CheckOut { get; }
        public int Nights { get; }
        public PriceBreakdown Price { get; }
        public IPriceStrategy PriceStrategy { get; }
        public IDiscountStrategy DiscountStrategy { get; }
        public BookingStatus Status { get; private set; } = BookingStatus.Created;
        public DateTime CreatedAt { get; }

        public string Recipient => !string.IsNullOrWhiteSpace(GuestEmail) ? GuestEmail : GuestPhone;

        public Booking(
            IRoom room,
            string guestName,
            DateTime checkIn,
            DateTime checkOut,
            IPriceStrategy priceStrategy,
            IDiscountStrategy? discountStrategy = null,
            string guestEmail = "",
            string guestPhone = "",
            NotificationManager? notificationManager = null,
            DateTime? bookingDate = null,
            PricingService? pricingService = null)
        {
            Room = room ?? throw new ArgumentNullException(nameof(room));
            GuestName = ValidateGuestName(guestName);
            GuestEmail = guestEmail?.Trim() ?? string.Empty;
            GuestPhone = guestPhone?.Trim() ?? string.Empty;
            PriceStrategy = priceStrategy ?? throw new ArgumentNullException(nameof(priceStrategy));
            DiscountStrategy = discountStrategy ?? new NoDiscountStrategy();
            CheckIn = checkIn.Date;
            CheckOut = checkOut.Date;
            Nights = (CheckOut - CheckIn).Days;

            if (Nights <= 0)
            {
                throw new ArgumentException("Дата выезда должна быть позже даты заезда.");
            }

            _notificationManager = notificationManager;
            CreatedAt = DateTime.Now;
            Price = (pricingService ?? new PricingService()).Calculate(
                Room,
                CheckIn,
                CheckOut,
                PriceStrategy,
                DiscountStrategy,
                bookingDate);

            Room.IsAvailable = false;
            Notify(BookingEvent.Created, "Бронирование создано", BuildText("создана"));
        }

        public void Confirm()
        {
            if (Status == BookingStatus.Cancelled)
            {
                throw new InvalidOperationException("Нельзя подтвердить отменённую бронь.");
            }

            if (Status == BookingStatus.Confirmed)
            {
                throw new InvalidOperationException("Бронь уже подтверждена.");
            }

            Status = BookingStatus.Confirmed;
            Room.IsAvailable = false;
            Notify(BookingEvent.Confirmed, "Бронирование подтверждено", BuildText("подтверждена"));
        }

        public void Cancel()
        {
            if (Status == BookingStatus.Cancelled)
            {
                throw new InvalidOperationException("Бронь уже отменена.");
            }

            Status = BookingStatus.Cancelled;
            Room.IsAvailable = true;
            Notify(BookingEvent.Cancelled, "Бронирование отменено", BuildText("отменена"));
        }

        private void Notify(BookingEvent bookingEvent, string subject, string text)
        {
            if (_notificationManager is null)
            {
                return;
            }

            var message = new NotificationMessage(bookingEvent, subject, text, Recipient);
            _notificationManager.Notify(message);
        }

        private string BuildText(string action)
        {
            return $"Бронь {action}: {GuestName}, номер {Room.RoomNumber} " +
                   $"({Room.Type.GetDisplayName()}), заезд {CheckIn:dd.MM.yyyy}, " +
                   $"выезд {CheckOut:dd.MM.yyyy}, итог {Price.Total:0} Br.";
        }

        private static string ValidateGuestName(string guestName)
        {
            if (string.IsNullOrWhiteSpace(guestName))
            {
                throw new ArgumentException("Имя гостя не может быть пустым.", nameof(guestName));
            }

            return guestName.Trim();
        }
    }
}
