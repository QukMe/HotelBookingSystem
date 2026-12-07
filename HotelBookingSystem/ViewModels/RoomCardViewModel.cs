using System;
using System.Windows.Input;

namespace HotelsManager.ViewModels
{
    public class RoomCardViewModel
    {
        public RoomCardViewModel(
            IRoom room,
            bool isAvailable,
            PriceBreakdown? price = null,
            ICommand? bookCommand = null)
        {
            Room = room ?? throw new ArgumentNullException(nameof(room));
            IsAvailable = isAvailable;
            Price = price;
            BookCommand = bookCommand;
        }

        public IRoom Room { get; }
        public string RoomNumber => Room.RoomNumber;
        public string TypeName => Room.Type.GetDisplayName();
        public string Description => Room.GetDescription();
        public string CapacityText => $"До {Room.Capacity} гостей";
        public string PriceText => $"{DisplayFormat.Money(Room.BasePrice)} / ночь";
        public bool IsAvailable { get; }
        public PriceBreakdown? Price { get; }
        public bool HasStay => Price is not null;
        public string TotalText => Price is null
            ? string.Empty
            : $"{DisplayFormat.Money(Price.Total)} за {Price.Nights} ноч.";
        public ICommand? BookCommand { get; }
        public bool ShowBookButton => IsAvailable && BookCommand is not null;
    }
}
