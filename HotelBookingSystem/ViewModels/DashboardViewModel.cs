using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace HotelsManager.ViewModels
{
    public class DashboardViewModel : PageViewModel
    {
        private readonly AppServices _services;

        private int _totalRooms;
        private int _availableRooms;
        private int _occupiedRooms;
        private int _activeBookings;
        private int _createdBookings;
        private int _confirmedBookings;
        private int _cancelledBookings;
        private decimal _revenue;

        public DashboardViewModel(AppServices services)
            : base("Обзор", "Ключевые показатели отеля")
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            UpcomingBookings = new ObservableCollection<BookingCardViewModel>();
            RoomTypeStats = new ObservableCollection<RoomTypeStatViewModel>();
            Refresh();
        }

        public int TotalRooms
        {
            get => _totalRooms;
            private set => SetProperty(ref _totalRooms, value);
        }

        public int AvailableRooms
        {
            get => _availableRooms;
            private set => SetProperty(ref _availableRooms, value);
        }

        public int OccupiedRooms
        {
            get => _occupiedRooms;
            private set
            {
                if (SetProperty(ref _occupiedRooms, value))
                {
                    OnPropertyChanged(nameof(OccupiedRoomsText));
                }
            }
        }

        public int ActiveBookings
        {
            get => _activeBookings;
            private set => SetProperty(ref _activeBookings, value);
        }

        public int CreatedBookings
        {
            get => _createdBookings;
            private set => SetProperty(ref _createdBookings, value);
        }

        public int ConfirmedBookings
        {
            get => _confirmedBookings;
            private set => SetProperty(ref _confirmedBookings, value);
        }

        public int CancelledBookings
        {
            get => _cancelledBookings;
            private set => SetProperty(ref _cancelledBookings, value);
        }

        public decimal Revenue
        {
            get => _revenue;
            private set
            {
                if (SetProperty(ref _revenue, value))
                {
                    OnPropertyChanged(nameof(RevenueText));
                }
            }
        }

        public string RevenueText => DisplayFormat.Money(Revenue);
        public string OccupiedRoomsText => $"{OccupiedRooms} из {TotalRooms}";
        public ObservableCollection<BookingCardViewModel> UpcomingBookings { get; }
        public ObservableCollection<RoomTypeStatViewModel> RoomTypeStats { get; }
        public bool HasUpcomingBookings => UpcomingBookings.Count > 0;

        public void Refresh()
        {
            var bookings = _services.HotelManager.Bookings;
            var activeBookings = bookings
                .Where(booking => booking.Status != BookingStatus.Cancelled)
                .ToList();

            TotalRooms = _services.HotelManager.Rooms.Count;
            AvailableRooms = _services.HotelManager.AvailableRoomCount;
            OccupiedRooms = activeBookings
                .Select(booking => booking.Room.RoomNumber)
                .Distinct()
                .Count();
            ActiveBookings = _services.HotelManager.ActiveBookingCount;
            CreatedBookings = bookings.Count(booking => booking.Status == BookingStatus.Created);
            ConfirmedBookings = bookings.Count(booking => booking.Status == BookingStatus.Confirmed);
            CancelledBookings = bookings.Count(booking => booking.Status == BookingStatus.Cancelled);
            Revenue = activeBookings.Sum(booking => booking.Price.Total);

            UpcomingBookings.Clear();

            foreach (var booking in activeBookings
                         .Where(booking => booking.CheckOut.Date >= DateTime.Today)
                         .OrderBy(booking => booking.CheckIn)
                         .Take(4))
            {
                UpcomingBookings.Add(new BookingCardViewModel(booking));
            }

            RoomTypeStats.Clear();

            foreach (var type in Enum.GetValues<RoomType>())
            {
                var totalRooms = _services.HotelManager.Rooms.Count(room => room.Type == type);
                var occupiedRooms = activeBookings
                    .Where(booking => booking.Room.Type == type)
                    .Select(booking => booking.Room.RoomNumber)
                    .Distinct()
                    .Count();

                RoomTypeStats.Add(new RoomTypeStatViewModel(type, totalRooms, occupiedRooms));
            }

            OnPropertyChanged(nameof(OccupiedRoomsText));
            OnPropertyChanged(nameof(HasUpcomingBookings));
        }
    }
}
