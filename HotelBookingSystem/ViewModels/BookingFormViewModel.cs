using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelsManager.ViewModels
{
    public class BookingFormViewModel : ViewModelBase
    {
        private readonly AppServices _services;
        private readonly RoomCardViewModel _room;

        private string _guestName = string.Empty;
        private string _guestEmail = string.Empty;
        private string _guestPhone = string.Empty;
        private DateTimeOffset? _checkIn;
        private DateTimeOffset? _checkOut;
        private IPriceStrategy _selectedPriceStrategy;
        private IDiscountStrategy _selectedDiscountStrategy;
        private PriceBreakdown? _price;
        private string _validationMessage = string.Empty;

        public BookingFormViewModel(
            AppServices services,
            RoomCardViewModel room,
            DateTimeOffset? checkIn,
            DateTimeOffset? checkOut)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _room = room ?? throw new ArgumentNullException(nameof(room));

            PriceStrategies = new List<IPriceStrategy>
            {
                new RegularPriceStrategy(),
                new SeasonalPriceStrategy(),
                new WeekendPriceStrategy()
            };

            DiscountStrategies = new List<IDiscountStrategy>
            {
                new NoDiscountStrategy(),
                new LongStayDiscountStrategy(),
                new EarlyBookingDiscountStrategy()
            };

            _selectedPriceStrategy = PriceStrategies[0];
            _selectedDiscountStrategy = DiscountStrategies[0];

            _checkIn = checkIn ?? new DateTimeOffset(DateTime.Today.AddDays(1));
            _checkOut = checkOut ?? new DateTimeOffset(DateTime.Today.AddDays(3));

            CreateCommand = new RelayCommand(_ => CreateBooking(), _ => CanCreate);
            CancelCommand = new RelayCommand(_ => Cancelled?.Invoke());

            Recalculate();
        }

        public event Action<Booking>? Created;
        public event Action? Cancelled;

        public RoomCardViewModel Room => _room;
        public IReadOnlyList<IPriceStrategy> PriceStrategies { get; }
        public IReadOnlyList<IDiscountStrategy> DiscountStrategies { get; }
        public RelayCommand CreateCommand { get; }
        public RelayCommand CancelCommand { get; }

        public string GuestName
        {
            get => _guestName;
            set
            {
                if (SetProperty(ref _guestName, value))
                {
                    ClearValidation();
                    NotifyCanCreateChanged();
                }
            }
        }

        public string GuestEmail
        {
            get => _guestEmail;
            set
            {
                if (SetProperty(ref _guestEmail, value))
                {
                    ClearValidation();
                    NotifyCanCreateChanged();
                }
            }
        }

        public string GuestPhone
        {
            get => _guestPhone;
            set
            {
                if (SetProperty(ref _guestPhone, value))
                {
                    ClearValidation();
                    NotifyCanCreateChanged();
                }
            }
        }

        public DateTimeOffset? CheckIn
        {
            get => _checkIn;
            set
            {
                if (SetProperty(ref _checkIn, value))
                {
                    ClearValidation();
                    Recalculate();
                }
            }
        }

        public DateTimeOffset? CheckOut
        {
            get => _checkOut;
            set
            {
                if (SetProperty(ref _checkOut, value))
                {
                    ClearValidation();
                    Recalculate();
                }
            }
        }

        public IPriceStrategy SelectedPriceStrategy
        {
            get => _selectedPriceStrategy;
            set
            {
                if (value is not null && SetProperty(ref _selectedPriceStrategy, value))
                {
                    Recalculate();
                }
            }
        }

        public IDiscountStrategy SelectedDiscountStrategy
        {
            get => _selectedDiscountStrategy;
            set
            {
                if (value is not null && SetProperty(ref _selectedDiscountStrategy, value))
                {
                    Recalculate();
                }
            }
        }

        public PriceBreakdown? Price
        {
            get => _price;
            private set => SetProperty(ref _price, value);
        }

        public bool HasPrice => Price is not null;
        public string NightsText => Price is null ? "—" : $"{Price.Nights} ноч.";
        public string BaseTotalText => Price is null ? "—" : DisplayFormat.Money(Price.BaseTotal);
        public string TariffName => SelectedPriceStrategy.Name;
        public string DiscountName => SelectedDiscountStrategy.Name;

        public string TariffAdjustmentText => Price is null
            ? "—"
            : Price.TariffAdjustment == 0m
                ? "—"
                : $"+ {DisplayFormat.Money(Price.TariffAdjustment)}";

        public string DiscountText => Price is null
            ? "—"
            : Price.DiscountAmount == 0m
                ? "—"
                : $"− {DisplayFormat.Money(Price.DiscountAmount)}";

        public string TotalText => Price is null ? "—" : DisplayFormat.Money(Price.Total);

        public string ValidationMessage
        {
            get => _validationMessage;
            private set
            {
                if (SetProperty(ref _validationMessage, value))
                {
                    OnPropertyChanged(nameof(HasValidationMessage));
                }
            }
        }

        public bool HasValidationMessage => !string.IsNullOrWhiteSpace(ValidationMessage);

        public bool CanCreate
        {
            get
            {
                if (string.IsNullOrWhiteSpace(GuestName))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(GuestEmail) && string.IsNullOrWhiteSpace(GuestPhone))
                {
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(GuestEmail) && !IsValidEmail(GuestEmail))
                {
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(GuestPhone) && !IsValidPhone(GuestPhone))
                {
                    return false;
                }

                if (!TryGetDates(out var checkIn, out var checkOut))
                {
                    return false;
                }

                return Price is not null &&
                       _services.HotelManager.IsRoomAvailableFor(_room.Room, checkIn, checkOut);
            }
        }

        private void Recalculate()
        {
            Price = null;

            if (TryGetDates(out var checkIn, out var checkOut))
            {
                try
                {
                    Price = _services.PricingService.Calculate(
                        _room.Room,
                        checkIn,
                        checkOut,
                        SelectedPriceStrategy,
                        SelectedDiscountStrategy,
                        DateTime.Today);
                }
                catch (ArgumentException)
                {
                    Price = null;
                }
            }

            OnPropertyChanged(nameof(HasPrice));
            OnPropertyChanged(nameof(NightsText));
            OnPropertyChanged(nameof(BaseTotalText));
            OnPropertyChanged(nameof(TariffName));
            OnPropertyChanged(nameof(DiscountName));
            OnPropertyChanged(nameof(TariffAdjustmentText));
            OnPropertyChanged(nameof(DiscountText));
            OnPropertyChanged(nameof(TotalText));
            NotifyCanCreateChanged();
        }

        private bool TryGetDates(out DateTime checkIn, out DateTime checkOut)
        {
            checkIn = default;
            checkOut = default;

            if (!CheckIn.HasValue || !CheckOut.HasValue)
            {
                return false;
            }

            checkIn = CheckIn.Value.Date;
            checkOut = CheckOut.Value.Date;

            return checkOut > checkIn && checkIn >= DateTime.Today;
        }

        private void CreateBooking()
        {
            ValidationMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(GuestName))
            {
                ValidationMessage = "Укажите имя гостя.";
                return;
            }

            if (string.IsNullOrWhiteSpace(GuestEmail) && string.IsNullOrWhiteSpace(GuestPhone))
            {
                ValidationMessage = "Укажите email или телефон для уведомлений.";
                return;
            }

            if (!string.IsNullOrWhiteSpace(GuestEmail) && !IsValidEmail(GuestEmail))
            {
                ValidationMessage = "Укажите корректный email.";
                return;
            }

            if (!string.IsNullOrWhiteSpace(GuestPhone) && !IsValidPhone(GuestPhone))
            {
                ValidationMessage = "Укажите корректный номер телефона.";
                return;
            }

            if (!TryGetDates(out var checkIn, out var checkOut))
            {
                ValidationMessage = "Проверьте даты: выезд позже заезда, заезд не в прошлом.";
                return;
            }

            if (!_services.HotelManager.IsRoomAvailableFor(_room.Room, checkIn, checkOut))
            {
                ValidationMessage = "Номер уже занят на выбранные даты.";
                return;
            }

            try
            {
                var booking = _services.BookingService.CreateBooking(
                    _room.Room,
                    GuestName,
                    checkIn,
                    checkOut,
                    SelectedPriceStrategy,
                    SelectedDiscountStrategy,
                    GuestEmail,
                    GuestPhone);

                Created?.Invoke(booking);
            }
            catch (InvalidOperationException exception)
            {
                ValidationMessage = exception.Message;
            }
            catch (ArgumentException exception)
            {
                ValidationMessage = exception.Message;
            }
        }

        private void ClearValidation()
        {
            ValidationMessage = string.Empty;
        }

        private void NotifyCanCreateChanged()
        {
            OnPropertyChanged(nameof(CanCreate));
            CreateCommand?.RaiseCanExecuteChanged();
        }

        private static bool IsValidEmail(string email)
        {
            var value = email.Trim();
            var atIndex = value.IndexOf('@');
            var dotIndex = value.LastIndexOf('.');

            return atIndex > 0 &&
                   dotIndex > atIndex + 1 &&
                   dotIndex < value.Length - 1 &&
                   !value.Contains(' ');
        }

        private static bool IsValidPhone(string phone)
        {
            return phone.Count(char.IsDigit) >= 5;
        }
    }
}
