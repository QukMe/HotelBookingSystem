using System;

namespace HotelsManager.ViewModels
{
    public class BookingCardViewModel
    {
        public BookingCardViewModel(Booking booking)
        {
            Booking = booking ?? throw new ArgumentNullException(nameof(booking));
        }

        public Booking Booking { get; }
        public string GuestName => Booking.GuestName;
        public string RoomText => $"Номер {Booking.Room.RoomNumber} · {Booking.Room.Type.GetDisplayName()}";
        public string PeriodText =>
            $"{DisplayFormat.Date(Booking.CheckIn)} — {DisplayFormat.Date(Booking.CheckOut)} · {Booking.Nights} ноч.";
        public string TotalText => DisplayFormat.Money(Booking.Price.Total);
        public bool IsCreated => Booking.Status == BookingStatus.Created;
        public bool IsConfirmed => Booking.Status == BookingStatus.Confirmed;
        public bool IsCancelled => Booking.Status == BookingStatus.Cancelled;

        public string StatusText => Booking.Status switch
        {
            BookingStatus.Created => "Создана",
            BookingStatus.Confirmed => "Подтверждена",
            BookingStatus.Cancelled => "Отменена",
            _ => Booking.Status.ToString()
        };

        public string ContactText
        {
            get
            {
                var parts = new[]
                {
                    Booking.GuestEmail,
                    Booking.GuestPhone
                };

                return string.Join(" · ", Array.FindAll(parts, part => !string.IsNullOrWhiteSpace(part)));
            }
        }

        public string CreatedText => $"Создана: {DisplayFormat.Moment(Booking.CreatedAt)}";
        public string TariffText => Booking.Price.TariffName;
        public string DiscountText => Booking.Price.DiscountName;
        public string BaseTotalText => DisplayFormat.Money(Booking.Price.BaseTotal);

        public string TariffAdjustmentText => Booking.Price.TariffAdjustment == 0m
            ? "—"
            : $"+ {DisplayFormat.Money(Booking.Price.TariffAdjustment)}";

        public string DiscountAmountText => Booking.Price.DiscountAmount == 0m
            ? "—"
            : $"− {DisplayFormat.Money(Booking.Price.DiscountAmount)}";
    }
}
