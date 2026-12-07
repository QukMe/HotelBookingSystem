using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HotelsManager
{
    public class HotelManager
    {
        private readonly List<IRoom> _rooms = new List<IRoom>();
        private readonly List<Booking> _bookings = new List<Booking>();
        private readonly NotificationManager _notificationManager;

        public HotelManager(NotificationManager notificationManager)
        {
            _notificationManager = notificationManager ?? throw new ArgumentNullException(nameof(notificationManager));
        }

        public IReadOnlyList<IRoom> Rooms => _rooms;

        public IReadOnlyList<Booking> Bookings => _bookings;

        public NotificationManager NotificationManager => _notificationManager;

        public int AvailableRoomCount => _rooms.Count(room => room.IsAvailable);

        public int ActiveBookingCount => _bookings.Count(booking => booking.Status != BookingStatus.Cancelled);

        public void AddRoom(IRoom room)
        {
            if (room is null)
            {
                throw new ArgumentNullException(nameof(room));
            }

            if (_rooms.Any(existing => existing.RoomNumber == room.RoomNumber))
            {
                throw new InvalidOperationException($"Номер {room.RoomNumber} уже добавлен в отель.");
            }

            _rooms.Add(room);
        }

        public void AddBooking(Booking booking)
        {
            if (booking is null)
            {
                throw new ArgumentNullException(nameof(booking));
            }

            if (!_rooms.Contains(booking.Room))
            {
                throw new InvalidOperationException($"Номер {booking.Room.RoomNumber} не принадлежит этому отелю.");
            }

            if (_bookings.Contains(booking))
            {
                throw new InvalidOperationException("Эта бронь уже добавлена.");
            }

            if (!IsRoomAvailableFor(booking.Room, booking.CheckIn, booking.CheckOut))
            {
                throw new InvalidOperationException("Номер занят на выбранные даты.");
            }

            _bookings.Add(booking);
        }

        public List<IRoom> FindAvailableRooms()
        {
            return Search(new SearchCriteria());
        }

        public List<IRoom> FindAvailableRooms(RoomType roomType)
        {
            return Search(new SearchCriteria { Type = roomType });
        }

        public List<IRoom> FindAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            return Search(new SearchCriteria { CheckIn = checkIn, CheckOut = checkOut });
        }

        public List<IRoom> Search(SearchCriteria criteria)
        {
            if (criteria is null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            ValidateCriteria(criteria);

            IEnumerable<IRoom> result = _rooms;

            if (criteria.Type.HasValue)
            {
                result = result.Where(room => room.Type == criteria.Type.Value);
            }

            if (criteria.MinCapacity.HasValue)
            {
                result = result.Where(room => room.Capacity >= criteria.MinCapacity.Value);
            }

            if (criteria.MaxPricePerNight.HasValue)
            {
                result = result.Where(room => room.BasePrice <= criteria.MaxPricePerNight.Value);
            }

            if (criteria.HasDateRange)
            {
                result = result.Where(room =>
                    IsRoomAvailableFor(room, criteria.CheckIn!.Value, criteria.CheckOut!.Value));
            }
            else
            {
                result = result.Where(room => room.IsAvailable);
            }

            return result
                .OrderBy(room => room.BasePrice)
                .ThenBy(room => room.RoomNumber)
                .ToList();
        }

        public bool IsRoomAvailableFor(IRoom room, DateTime checkIn, DateTime checkOut)
        {
            if (room is null)
            {
                throw new ArgumentNullException(nameof(room));
            }

            var start = checkIn.Date;
            var end = checkOut.Date;

            if (end <= start)
            {
                throw new ArgumentException("Дата выезда должна быть позже даты заезда.");
            }

            return !_bookings.Any(booking =>
                booking.Status != BookingStatus.Cancelled &&
                booking.Room.RoomNumber == room.RoomNumber &&
                booking.CheckIn < end &&
                start < booking.CheckOut);
        }

        public Dictionary<RoomType, int> GetRoomStatistics()
        {
            var statistics = new Dictionary<RoomType, int>();

            foreach (var type in Enum.GetValues<RoomType>())
            {
                statistics[type] = _rooms.Count(room => room.Type == type);
            }

            return statistics;
        }

        public string GetStatusReport()
        {
            var builder = new StringBuilder();
            builder.AppendLine($"Всего номеров: {_rooms.Count}");
            builder.AppendLine($"Свободных номеров: {AvailableRoomCount}");
            builder.AppendLine($"Активных броней: {ActiveBookingCount}");

            foreach (var pair in GetRoomStatistics())
            {
                builder.AppendLine($"{pair.Key.GetDisplayName()}: {pair.Value}");
            }

            return builder.ToString().TrimEnd();
        }

        private static void ValidateCriteria(SearchCriteria criteria)
        {
            if (criteria.CheckIn.HasValue != criteria.CheckOut.HasValue)
            {
                throw new ArgumentException("Для поиска по датам укажите и дату заезда, и дату выезда.");
            }

            if (criteria.HasDateRange && criteria.CheckOut!.Value.Date <= criteria.CheckIn!.Value.Date)
            {
                throw new ArgumentException("Дата выезда должна быть позже даты заезда.");
            }

            if (criteria.MinCapacity is <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(criteria), "Минимальная вместимость должна быть больше нуля.");
            }

            if (criteria.MaxPricePerNight is < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(criteria), "Максимальная цена не может быть отрицательной.");
            }
        }
    }
}
