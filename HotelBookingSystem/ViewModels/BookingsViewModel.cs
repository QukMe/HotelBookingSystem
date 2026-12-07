using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace HotelsManager.ViewModels
{
    public class BookingsViewModel : PageViewModel
    {
        private readonly AppServices _services;
        private BookingStatusOption _selectedStatusFilter;
        private BookingCardViewModel? _selectedBooking;
        private string _summaryText = string.Empty;
        private string _actionMessage = string.Empty;
        private bool _actionMessageIsError;

        public BookingsViewModel(AppServices services)
            : base("Бронирования", "Активные и отменённые брони")
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));

            StatusFilters = new List<BookingStatusOption>
            {
                new BookingStatusOption("Все брони", null),
                new BookingStatusOption("Созданные", BookingStatus.Created),
                new BookingStatusOption("Подтверждённые", BookingStatus.Confirmed),
                new BookingStatusOption("Отменённые", BookingStatus.Cancelled)
            };

            _selectedStatusFilter = StatusFilters[0];
            Bookings = new ObservableCollection<BookingCardViewModel>();

            ConfirmCommand = new RelayCommand(_ => ConfirmSelected(), _ => CanConfirmSelected);
            CancelCommand = new RelayCommand(_ => CancelSelected(), _ => CanCancelSelected);

            Refresh();
        }

        public event Action? BookingsChanged;

        public IReadOnlyList<BookingStatusOption> StatusFilters { get; }
        public ObservableCollection<BookingCardViewModel> Bookings { get; }
        public RelayCommand ConfirmCommand { get; }
        public RelayCommand CancelCommand { get; }

        public BookingStatusOption SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set
            {
                if (value is null)
                {
                    return;
                }

                if (SetProperty(ref _selectedStatusFilter, value))
                {
                    ApplyFilter(SelectedBooking?.Booking);
                }
            }
        }

        public BookingCardViewModel? SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                if (SetProperty(ref _selectedBooking, value))
                {
                    OnPropertyChanged(nameof(HasSelectedBooking));
                    UpdateCommands();
                }
            }
        }

        public bool HasSelectedBooking => SelectedBooking is not null;
        public bool IsEmpty => Bookings.Count == 0;

        public string SummaryText
        {
            get => _summaryText;
            private set => SetProperty(ref _summaryText, value);
        }

        public string ActionMessage
        {
            get => _actionMessage;
            private set
            {
                if (SetProperty(ref _actionMessage, value))
                {
                    OnPropertyChanged(nameof(HasActionMessage));
                    OnPropertyChanged(nameof(ActionMessageIsSuccess));
                }
            }
        }

        public bool ActionMessageIsError
        {
            get => _actionMessageIsError;
            private set
            {
                if (SetProperty(ref _actionMessageIsError, value))
                {
                    OnPropertyChanged(nameof(ActionMessageIsSuccess));
                }
            }
        }

        public bool HasActionMessage => !string.IsNullOrWhiteSpace(ActionMessage);
        public bool ActionMessageIsSuccess => HasActionMessage && !ActionMessageIsError;
        public bool CanConfirmSelected =>
            SelectedBooking is not null &&
            SelectedBooking.Booking.Status == BookingStatus.Created;

        public bool CanCancelSelected =>
            SelectedBooking is not null &&
            SelectedBooking.Booking.Status != BookingStatus.Cancelled;

        public void Refresh()
        {
            ApplyFilter(SelectedBooking?.Booking);
        }

        public void ShowAllBookings()
        {
            SelectedStatusFilter = StatusFilters[0];
            Refresh();
        }

        private void ApplyFilter(Booking? selectedBooking)
        {
            var allBookings = _services.HotelManager.Bookings;
            var filter = SelectedStatusFilter.Value;

            var filtered = allBookings
                .Where(booking => filter is null || booking.Status == filter.Value)
                .OrderByDescending(booking => booking.CreatedAt)
                .ToList();

            Bookings.Clear();
            BookingCardViewModel? newSelection = null;

            foreach (var booking in filtered)
            {
                var card = new BookingCardViewModel(booking);
                Bookings.Add(card);

                if (newSelection is null && booking == selectedBooking)
                {
                    newSelection = card;
                }
            }

            SelectedBooking = newSelection ?? Bookings.FirstOrDefault();

            SummaryText = filter is null
                ? $"Всего броней: {Bookings.Count}"
                : $"Показано: {Bookings.Count} из {allBookings.Count}";

            OnPropertyChanged(nameof(IsEmpty));
        }

        private void ConfirmSelected()
        {
            ActionMessage = string.Empty;
            ActionMessageIsError = false;

            if (SelectedBooking is null)
            {
                return;
            }

            try
            {
                _services.BookingService.Confirm(SelectedBooking.Booking);
                ActionMessage = $"Бронь для {SelectedBooking.GuestName} подтверждена.";
                ActionMessageIsError = false;
                Refresh();
                BookingsChanged?.Invoke();
            }
            catch (InvalidOperationException exception)
            {
                ActionMessage = exception.Message;
                ActionMessageIsError = true;
            }
        }

        private void CancelSelected()
        {
            ActionMessage = string.Empty;
            ActionMessageIsError = false;

            if (SelectedBooking is null)
            {
                return;
            }

            try
            {
                _services.BookingService.Cancel(SelectedBooking.Booking);
                ActionMessage = $"Бронь для {SelectedBooking.GuestName} отменена.";
                ActionMessageIsError = false;
                Refresh();
                BookingsChanged?.Invoke();
            }
            catch (InvalidOperationException exception)
            {
                ActionMessage = exception.Message;
                ActionMessageIsError = true;
            }
        }

        private void UpdateCommands()
        {
            OnPropertyChanged(nameof(CanConfirmSelected));
            OnPropertyChanged(nameof(CanCancelSelected));
            ConfirmCommand.RaiseCanExecuteChanged();
            CancelCommand.RaiseCanExecuteChanged();
        }
    }
}
