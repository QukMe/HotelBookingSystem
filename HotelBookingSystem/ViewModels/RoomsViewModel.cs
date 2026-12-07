using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace HotelsManager.ViewModels
{
    public class RoomsViewModel : PageViewModel
    {
        private readonly AppServices _services;
        private string _summaryText = string.Empty;

        public RoomsViewModel(AppServices services)
            : base("Номера", "Номерной фонд отеля")
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            Rooms = new ObservableCollection<RoomCardViewModel>();
            Refresh();
        }

        public ObservableCollection<RoomCardViewModel> Rooms { get; }

        public bool HasRooms => Rooms.Count > 0;

        public string SummaryText
        {
            get => _summaryText;
            private set => SetProperty(ref _summaryText, value);
        }

        public void Refresh()
        {
            Rooms.Clear();

            foreach (var room in _services.HotelManager.Rooms)
            {
                Rooms.Add(new RoomCardViewModel(room, room.IsAvailable));
            }

            SummaryText =
                $"Всего номеров: {Rooms.Count} · свободно: " +
                $"{Rooms.Count(card => card.IsAvailable)}";

            OnPropertyChanged(nameof(HasRooms));
        }
    }
}
