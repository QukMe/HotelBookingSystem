using System;

namespace HotelsManager
{
    public static class RoomTypeExtensions
    {
        public static string GetDisplayName(this RoomType type)
        {
            return type switch
            {
                RoomType.Standard => "Стандарт",
                RoomType.Deluxe => "Делюкс",
                RoomType.Suite => "Люкс",
                RoomType.Family => "Семейный",
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип номера.")
            };
        }
    }
}
