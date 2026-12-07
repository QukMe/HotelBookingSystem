namespace HotelsManager
{
    public class DeluxeRoom : RoomBase
    {
        public DeluxeRoom(string roomNumber)
        {
            RoomNumber = roomNumber;
        }

        public override RoomType Type => RoomType.Deluxe;
        public override decimal BasePrice => 280m;
        public override int Capacity => 3;

        public override string GetDescription()
        {
            return $"Номер делюкс {RoomNumber} с видом на город";
        }
    }
}
