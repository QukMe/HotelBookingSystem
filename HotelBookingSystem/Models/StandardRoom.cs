namespace HotelsManager
{
    public class StandardRoom : RoomBase
    {
        public StandardRoom(string roomNumber)
        {
            RoomNumber = roomNumber;
        }

        public override RoomType Type => RoomType.Standard;
        public override decimal BasePrice => 180m;
        public override int Capacity => 2;

        public override string GetDescription()
        {
            return $"Стандартный номер {RoomNumber} с двуспальной кроватью";
        }
    }
}
