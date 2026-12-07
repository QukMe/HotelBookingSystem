using System;
using System.Collections.ObjectModel;
using System.Globalization;

namespace HotelsManager.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly AppServices _services;
        private readonly DashboardViewModel _dashboard;
        private readonly RoomsViewModel _rooms;
        private readonly SearchViewModel _search;
        private readonly BookingsViewModel _bookings;
        private readonly NotificationsViewModel _notifications;

        private NavigationItem _selectedSection;
        private BookingFormViewModel? _activeBookingForm;
        private string _successMessage = string.Empty;
        private string _errorMessage = string.Empty;
        private string _statusText = string.Empty;

        public MainWindowViewModel(AppServices services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));

            _dashboard = new DashboardViewModel(services);
            _rooms = new RoomsViewModel(services);
            _search = new SearchViewModel(services);
            _bookings = new BookingsViewModel(services);
            _notifications = new NotificationsViewModel(services);

            _search.BookingRequested += OpenBookingForm;
            _bookings.BookingsChanged += RefreshDataPages;

            Sections = new ObservableCollection<NavigationItem>
            {
                new NavigationItem("Обзор", "◉", _dashboard),
                new NavigationItem("Номера", "▤", _rooms),
                new NavigationItem("Поиск", "⌕", _search),
                new NavigationItem("Бронирования", "▦", _bookings),
                new NavigationItem("Уведомления", "✉", _notifications)
            };

            _selectedSection = Sections[0];

            HotelName = "Отель Aurora";
            HotelSubtitle = "Панель управления";
            Today = DateTime.Today.ToString("dd MMMM yyyy", new CultureInfo("ru-RU"));

            DismissMessageCommand = new RelayCommand(_ => SuccessMessage = string.Empty);
            DismissErrorCommand = new RelayCommand(_ => ErrorMessage = string.Empty);
            UpdateStatusText();
        }

        public string HotelName { get; }
        public string HotelSubtitle { get; }
        public string Today { get; }

        public ObservableCollection<NavigationItem> Sections { get; }

        public NavigationItem SelectedSection
        {
            get => _selectedSection;
            set
            {
                if (value is null)
                {
                    return;
                }

                if (SetProperty(ref _selectedSection, value))
                {
                    OnPropertyChanged(nameof(CurrentPage));
                }
            }
        }

        public PageViewModel CurrentPage => SelectedSection.Page;

        public BookingFormViewModel? ActiveBookingForm
        {
            get => _activeBookingForm;
            private set
            {
                if (SetProperty(ref _activeBookingForm, value))
                {
                    OnPropertyChanged(nameof(HasActiveBookingForm));
                }
            }
        }

        public bool HasActiveBookingForm => ActiveBookingForm is not null;

        public string SuccessMessage
        {
            get => _successMessage;
            private set
            {
                if (SetProperty(ref _successMessage, value))
                {
                    OnPropertyChanged(nameof(HasSuccessMessage));
                }
            }
        }

        public bool HasSuccessMessage => !string.IsNullOrWhiteSpace(SuccessMessage);

        public string ErrorMessage
        {
            get => _errorMessage;
            private set
            {
                if (SetProperty(ref _errorMessage, value))
                {
                    OnPropertyChanged(nameof(HasErrorMessage));
                }
            }
        }

        public bool HasErrorMessage => !string.IsNullOrWhiteSpace(ErrorMessage);

        public string StatusText
        {
            get => _statusText;
            private set => SetProperty(ref _statusText, value);
        }

        public RelayCommand DismissMessageCommand { get; }
        public RelayCommand DismissErrorCommand { get; }

        public void ShowUnexpectedError(Exception exception)
        {
            if (exception is null)
            {
                return;
            }

            ErrorMessage =
                "Что-то пошло не так. Действие отменено, данные не изменены. " +
                $"Подробности: {exception.Message}";
        }

        private void OpenBookingForm(
            RoomCardViewModel room,
            DateTimeOffset? checkIn,
            DateTimeOffset? checkOut)
        {
            if (room is null)
            {
                return;
            }

            var form = new BookingFormViewModel(_services, room, checkIn, checkOut);
            form.Created += OnBookingCreated;
            form.Cancelled += CloseBookingForm;

            SuccessMessage = string.Empty;
            ActiveBookingForm = form;
        }

        private void CloseBookingForm()
        {
            ActiveBookingForm = null;
        }

        private void OnBookingCreated(Booking booking)
        {
            ActiveBookingForm = null;

            _bookings.ShowAllBookings();
            RefreshDataPages();

            SelectedSection = Sections[3];
            SuccessMessage =
                $"Бронь создана: {booking.GuestName}, номер {booking.Room.RoomNumber}, " +
                $"итог {DisplayFormat.Money(booking.Price.Total)}.";
        }

        private void RefreshDataPages()
        {
            _dashboard.Refresh();
            _rooms.Refresh();
            _search.Refresh();
            _notifications.Refresh();
            UpdateStatusText();
        }

        private void UpdateStatusText()
        {
            StatusText =
                $"{_services.HotelManager.Rooms.Count} номеров · " +
                $"активных броней: {_services.HotelManager.ActiveBookingCount} · " +
                $"каналов уведомлений: {_services.NotificationManager.Subscriptions.Count}";
        }
    }
}
