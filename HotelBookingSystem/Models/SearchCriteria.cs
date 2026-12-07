using System;

namespace HotelsManager
{
    public class SearchCriteria
    {
        public RoomType? Type { get; set; }
        public int? MinCapacity { get; set; }
        public decimal? MaxPricePerNight { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        public bool HasDateRange => CheckIn.HasValue && CheckOut.HasValue;

        public bool IsEmpty =>
            Type is null &&
            MinCapacity is null &&
            MaxPricePerNight is null &&
            !HasDateRange;
    }
}
