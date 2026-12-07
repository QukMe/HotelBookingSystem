using System;

namespace HotelsManager
{
    public class RoomFactory
    {
        public IRoom CreateRoom(RoomType type, string roomNumber)
        {
            return type switch
            {
                RoomType.Standard => CreateStandardRoom(roomNumber),
                RoomType.Deluxe => CreateDeluxeRoom(roomNumber),
                RoomType.Suite => CreateSuite(roomNumber),
                RoomType.Family => CreateFamilyRoom(roomNumber),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип номера.")
            };
        }

        public IRoom CreateStandardRoom(string roomNumber)
        {
            return new StandardRoom(ValidateRoomNumber(roomNumber));
        }

        public IRoom CreateDeluxeRoom(string roomNumber)
        {
            return new DeluxeRoom(ValidateRoomNumber(roomNumber));
        }

        public IRoom CreateSuite(string roomNumber)
        {
            return new Suite(ValidateRoomNumber(roomNumber));
        }

        public IRoom CreateFamilyRoom(string roomNumber)
        {
            return new FamilyRoom(ValidateRoomNumber(roomNumber));
        }

        private static string ValidateRoomNumber(string roomNumber)
        {
            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                throw new ArgumentException("Номер комнаты не может быть пустым.", nameof(roomNumber));
            }

            return roomNumber.Trim();
        }
    }
}
