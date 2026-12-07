using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace HotelsManager.ViewModels
{
    public class SearchViewModel : PageViewModel
    {
        private readonly AppServices _services;

        private RoomTypeOption _selectedType;
        private string _guestsText = string.Empty;
        private string _maxPriceText = string.Empty;
        private DateTimeOffset? _checkIn;
        private DateTimeOffset? _checkOut;
        private string _validationMessage = string.Empty;
        private string _actionMessage = string.Empty;
        private bool _hasSearched;
        private RoomCardViewModel? _selectedRoom;

        public SearchViewModel(AppServices services)
            : base("Поиск", "Подбор доступного номера по критериям")
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));

            RoomTypeOptions = new List<RoomTypeOption>
            {
                new RoomTypeOption("Любой тип", null),
                new RoomTypeOption("Стандарт", RoomType.Standard),
                new RoomTypeOption("Делюкс", RoomType.Deluxe),
                new RoomTypeOption("Люкс", RoomType.Suite),
                new RoomTypeOption("Семейный", RoomType.Family)
            };

            _selectedType = RoomTypeOptions[0];
            Results = new ObservableCollection<RoomCardViewModel>();

            SearchCommand = new RelayCommand(_ => Search());
            ResetCommand = new RelayCommand(_ => Reset());
            BookRoomCommand = new RelayCommand(parameter =>
            {
                if (parameter is RoomCardViewModel card)
                {
                    SelectRoom(card);
                }
            });

            Search();
        }

        public event Action<RoomCardViewModel, DateTimeOffset?, DateTimeOffset?>? BookingRequested;

        public IReadOnlyList<RoomTypeOption> RoomTypeOptions { get; }
        public ObservableCollection<RoomCardViewModel> Results { get; }
        public RelayCommand SearchCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand BookRoomCommand { get; }

        public RoomTypeOption SelectedType
        {
            get => _selectedType;
            set => SetProperty(ref _selectedType, value);
        }

        public string GuestsText
        {
            get => _guestsText;
            set => SetProperty(ref _guestsText, value);
        }

        public string MaxPriceText
        {
            get => _maxPriceText;
            set => SetProperty(ref _maxPriceText, value);
        }

        public DateTimeOffset? CheckIn
        {
            get => _checkIn;
            set => SetProperty(ref _checkIn, value);
        }

        public DateTimeOffset? CheckOut
        {
            get => _checkOut;
            set => SetProperty(ref _checkOut, value);
        }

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

        public string ActionMessage
        {
            get => _actionMessage;
            private set
            {
                if (SetProperty(ref _actionMessage, value))
                {
                    OnPropertyChanged(nameof(HasActionMessage));
                }
            }
        }

        public bool HasActionMessage => !string.IsNullOrWhiteSpace(ActionMessage);

        public bool HasSearched
        {
            get => _hasSearched;
            private set => SetProperty(ref _hasSearched, value);
        }

        public bool HasResults => HasSearched && Results.Count > 0;
        public bool IsEmpty => HasSearched && Results.Count == 0;

        public string ResultsSummary => HasSearched
            ? $"Найдено номеров: {Results.Count}"
            : string.Empty;

        public RoomCardViewModel? SelectedRoom
        {
            get => _selectedRoom;
            private set
            {
                if (SetProperty(ref _selectedRoom, value))
                {
                    OnPropertyChanged(nameof(HasSelectedRoom));
                }
            }
        }

        public bool HasSelectedRoom => SelectedRoom is not null;

        public void Refresh()
        {
            Search();
        }

        private void Search()
        {
            ValidationMessage = string.Empty;
            ActionMessage = string.Empty;

            if (!TryBuildCriteria(out var criteria, out var error))
            {
                ValidationMessage = error;
                Results.Clear();
                HasSearched = false;
                NotifyResultsChanged();
                return;
            }

            List<IRoom> rooms;

            try
            {
                rooms = _services.BookingService.SearchAvailableRooms(criteria);
            }
            catch (Exception exception)
            {
                ValidationMessage = exception.Message;
                Results.Clear();
                HasSearched = false;
                NotifyResultsChanged();
                return;
            }

            Results.Clear();

            foreach (var room in rooms)
            {
                PriceBreakdown? price = null;

                if (criteria.HasDateRange)
                {
                    price = _services.PricingService.Calculate(
                        room,
                        criteria.CheckIn!.Value,
                        criteria.CheckOut!.Value,
                        new RegularPriceStrategy(),
                        new NoDiscountStrategy(),
                        DateTime.Today);
                }

                Results.Add(new RoomCardViewModel(room, true, price, BookRoomCommand));
            }

            HasSearched = true;
            NotifyResultsChanged();
        }

        private void Reset()
        {
            GuestsText = string.Empty;
            MaxPriceText = string.Empty;
            CheckIn = null;
            CheckOut = null;
            SelectedType = RoomTypeOptions[0];
            Search();
        }

        private void SelectRoom(RoomCardViewModel room)
        {
            SelectedRoom = room;
            ActionMessage = $"Номер {room.RoomNumber} выбран для бронирования.";
            BookingRequested?.Invoke(room, CheckIn, CheckOut);
        }

        private bool TryBuildCriteria(out SearchCriteria criteria, out string error)
        {
            criteria = new SearchCriteria();
            error = string.Empty;

            int? minCapacity = null;

            if (!string.IsNullOrWhiteSpace(GuestsText))
            {
                if (!int.TryParse(GuestsText.Trim(), out var guests) || guests <= 0)
                {
                    error = "Количество гостей должно быть положительным числом.";
                    return false;
                }

                minCapacity = guests;
            }

            decimal? maxPrice = null;

            if (!string.IsNullOrWhiteSpace(MaxPriceText))
            {
                if (!decimal.TryParse(
                        MaxPriceText.Trim(),
                        NumberStyles.Number,
                        CultureInfo.CurrentCulture,
                        out var price) ||
                    price < 0)
                {
                    error = "Максимальная цена должна быть неотрицательным числом.";
                    return false;
                }

                maxPrice = price;
            }

            var checkIn = CheckIn?.Date;
            var checkOut = CheckOut?.Date;

            if (checkIn.HasValue != checkOut.HasValue)
            {
                error = "Укажите обе даты: заезд и выезд.";
                return false;
            }

            if (checkIn.HasValue && checkOut.HasValue)
            {
                if (checkOut.Value <= checkIn.Value)
                {
                    error = "Дата выезда должна быть позже даты заезда.";
                    return false;
                }

                if (checkIn.Value < DateTime.Today)
                {
                    error = "Дата заезда не может быть в прошлом.";
                    return false;
                }
            }

            criteria = new SearchCriteria
            {
                Type = SelectedType?.Value,
                MinCapacity = minCapacity,
                MaxPricePerNight = maxPrice,
                CheckIn = checkIn,
                CheckOut = checkOut
            };

            return true;
        }

        private void NotifyResultsChanged()
        {
            OnPropertyChanged(nameof(HasResults));
            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(ResultsSummary));
        }
    }
}
