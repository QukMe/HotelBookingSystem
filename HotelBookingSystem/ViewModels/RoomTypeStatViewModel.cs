namespace HotelsManager.ViewModels
{
    public class RoomTypeStatViewModel
    {
        public RoomTypeStatViewModel(RoomType type, int totalRooms, int occupiedRooms)
        {
            TypeName = type.GetDisplayName();
            TotalRooms = totalRooms;
            OccupiedRooms = occupiedRooms;
            OccupancyPercent = totalRooms == 0
                ? 0
                : occupiedRooms * 100.0 / totalRooms;
        }

        public string TypeName { get; }
        public int TotalRooms { get; }
        public int OccupiedRooms { get; }
        public double OccupancyPercent { get; }
        public string OccupancyText => $"{OccupiedRooms} из {TotalRooms}";
    }
}
