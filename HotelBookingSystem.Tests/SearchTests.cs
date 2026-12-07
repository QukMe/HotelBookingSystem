using System;
using System.Linq;

namespace HotelsManager.Tests
{
    public class SearchTests
    {
        private readonly HotelManager _hotel;

        public SearchTests()
        {
            _hotel = new HotelManager(new NotificationManager());
            _hotel.AddRoom(new StandardRoom("101"));
            _hotel.AddRoom(new DeluxeRoom("201"));
            _hotel.AddRoom(new Suite("301"));
            _hotel.AddRoom(new FamilyRoom("401"));
        }

        [Fact]
        public void Search_WithoutCriteria_ReturnsAllRoomsSortedByPrice()
        {
            var rooms = _hotel.Search(new SearchCriteria());

            Assert.Equal(new[] { "101", "201", "401", "301" }, rooms.Select(room => room.RoomNumber));
        }

        [Fact]
        public void Search_FiltersByType()
        {
            var rooms = _hotel.Search(new SearchCriteria { Type = RoomType.Family });

            var room = Assert.Single(rooms);
            Assert.Equal(RoomType.Family, room.Type);
            Assert.Equal("401", room.RoomNumber);
        }

        [Fact]
        public void Search_FiltersByMinimumCapacity()
        {
            var rooms = _hotel.Search(new SearchCriteria { MinCapacity = 4 });

            Assert.Equal(new[] { "401", "301" }, rooms.Select(room => room.RoomNumber));
        }

        [Fact]
        public void Search_FiltersByMaximumPrice()
        {
            var rooms = _hotel.Search(new SearchCriteria { MaxPricePerNight = 300m });

            Assert.Equal(new[] { "101", "201" }, rooms.Select(room => room.RoomNumber));
        }

        [Fact]
        public void Search_CombinesFilters()
        {
            var rooms = _hotel.Search(new SearchCriteria
            {
                Type = RoomType.Family,
                MinCapacity = 5,
                MaxPricePerNight = 350m
            });

            var room = Assert.Single(rooms);
            Assert.Equal("401", room.RoomNumber);
        }

        [Fact]
        public void Search_ReturnsEmptyListWhenNothingMatches()
        {
            var rooms = _hotel.Search(new SearchCriteria
            {
                Type = RoomType.Family,
                MaxPricePerNight = 100m
            });

            Assert.Empty(rooms);
        }

        [Fact]
        public void Search_ExcludesRoomBookedForOverlappingDates()
        {
            var room = _hotel.Rooms.Single(item => item.RoomNumber == "101");
            _hotel.AddBooking(new Booking(
                room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy()));

            var rooms = _hotel.Search(new SearchCriteria
            {
                CheckIn = new DateTime(2026, 7, 2),
                CheckOut = new DateTime(2026, 7, 4)
            });

            Assert.DoesNotContain(rooms, item => item.RoomNumber == "101");
            Assert.Equal(3, rooms.Count);
        }

        [Fact]
        public void Search_AllowsCheckInOnCheckoutDay()
        {
            var room = _hotel.Rooms.Single(item => item.RoomNumber == "101");
            _hotel.AddBooking(new Booking(
                room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy()));

            var rooms = _hotel.Search(new SearchCriteria
            {
                CheckIn = new DateTime(2026, 7, 3),
                CheckOut = new DateTime(2026, 7, 5)
            });

            Assert.Contains(rooms, item => item.RoomNumber == "101");
        }

        [Fact]
        public void Search_AllowsCheckoutOnCheckInDay()
        {
            var room = _hotel.Rooms.Single(item => item.RoomNumber == "101");
            _hotel.AddBooking(new Booking(
                room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy()));

            var rooms = _hotel.Search(new SearchCriteria
            {
                CheckIn = new DateTime(2026, 6, 29),
                CheckOut = new DateTime(2026, 7, 1)
            });

            Assert.Contains(rooms, item => item.RoomNumber == "101");
        }

        [Fact]
        public void Search_IgnoresCancelledBooking()
        {
            var room = _hotel.Rooms.Single(item => item.RoomNumber == "101");
            var booking = new Booking(
                room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());
            _hotel.AddBooking(booking);
            booking.Cancel();

            var rooms = _hotel.Search(new SearchCriteria
            {
                CheckIn = new DateTime(2026, 7, 1),
                CheckOut = new DateTime(2026, 7, 3)
            });

            Assert.Contains(rooms, item => item.RoomNumber == "101");
        }

        [Fact]
        public void Search_WithoutDates_RespectsAvailabilityFlag()
        {
            var room = _hotel.Rooms.Single(item => item.RoomNumber == "101");
            _hotel.AddBooking(new Booking(
                room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy()));

            var rooms = _hotel.FindAvailableRooms();

            Assert.DoesNotContain(rooms, item => item.RoomNumber == "101");
        }

        [Fact]
        public void FindAvailableRooms_ByType_ReturnsOnlyMatchingType()
        {
            var rooms = _hotel.FindAvailableRooms(RoomType.Deluxe);

            var room = Assert.Single(rooms);
            Assert.Equal("201", room.RoomNumber);
        }

        [Fact]
        public void FindAvailableRooms_ByDates_UsesDateAvailability()
        {
            var room = _hotel.Rooms.Single(item => item.RoomNumber == "101");
            _hotel.AddBooking(new Booking(
                room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy()));

            var rooms = _hotel.FindAvailableRooms(
                new DateTime(2026, 7, 2),
                new DateTime(2026, 7, 4));

            Assert.DoesNotContain(rooms, item => item.RoomNumber == "101");
        }

        [Fact]
        public void Search_RejectsInvalidCriteria()
        {
            Assert.Throws<ArgumentNullException>(() => _hotel.Search(null!));

            Assert.Throws<ArgumentException>(() => _hotel.Search(new SearchCriteria
            {
                CheckIn = new DateTime(2026, 7, 1)
            }));

            Assert.Throws<ArgumentException>(() => _hotel.Search(new SearchCriteria
            {
                CheckOut = new DateTime(2026, 7, 3)
            }));

            Assert.Throws<ArgumentException>(() => _hotel.Search(new SearchCriteria
            {
                CheckIn = new DateTime(2026, 7, 3),
                CheckOut = new DateTime(2026, 7, 1)
            }));

            Assert.Throws<ArgumentOutOfRangeException>(() => _hotel.Search(new SearchCriteria
            {
                MinCapacity = 0
            }));

            Assert.Throws<ArgumentOutOfRangeException>(() => _hotel.Search(new SearchCriteria
            {
                MaxPricePerNight = -1m
            }));
        }

        [Fact]
        public void IsRoomAvailableFor_RejectsInvalidArguments()
        {
            var room = _hotel.Rooms[0];
            var checkIn = new DateTime(2026, 7, 1);

            Assert.Throws<ArgumentNullException>(() => _hotel.IsRoomAvailableFor(
                null!, checkIn, checkIn.AddDays(1)));

            Assert.Throws<ArgumentException>(() => _hotel.IsRoomAvailableFor(
                room, checkIn, checkIn));
        }

        [Fact]
        public void AddRoom_RejectsNullAndDuplicateNumbers()
        {
            Assert.Throws<ArgumentNullException>(() => _hotel.AddRoom(null!));
            Assert.Throws<InvalidOperationException>(() => _hotel.AddRoom(new StandardRoom("101")));
        }

        [Fact]
        public void AddBooking_RejectsInvalidBookings()
        {
            Assert.Throws<ArgumentNullException>(() => _hotel.AddBooking(null!));

            var foreignRoom = new StandardRoom("999");
            var foreignBooking = new Booking(
                foreignRoom,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());

            Assert.Throws<InvalidOperationException>(() => _hotel.AddBooking(foreignBooking));

            var room = _hotel.Rooms.Single(item => item.RoomNumber == "101");
            var first = new Booking(
                room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());
            _hotel.AddBooking(first);

            Assert.Throws<InvalidOperationException>(() => _hotel.AddBooking(first));

            var overlapping = new Booking(
                room,
                "Пётр Иванов",
                new DateTime(2026, 7, 2),
                new DateTime(2026, 7, 4),
                new RegularPriceStrategy());

            Assert.Throws<InvalidOperationException>(() => _hotel.AddBooking(overlapping));
        }

        [Fact]
        public void Statistics_CountRoomsBookingsAndTypes()
        {
            var room = _hotel.Rooms.Single(item => item.RoomNumber == "101");
            _hotel.AddBooking(new Booking(
                room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy()));

            var statistics = _hotel.GetRoomStatistics();

            Assert.Equal(4, statistics.Values.Sum());
            Assert.All(statistics.Values, count => Assert.Equal(1, count));
            Assert.Equal(3, _hotel.AvailableRoomCount);
            Assert.Equal(1, _hotel.ActiveBookingCount);
            Assert.Contains("Активных броней: 1", _hotel.GetStatusReport());
            Assert.Contains("Семейный: 1", _hotel.GetStatusReport());
        }

        [Fact]
        public void Statistics_IgnoreCancelledBookingsInActiveCount()
        {
            var room = _hotel.Rooms.Single(item => item.RoomNumber == "101");
            var booking = new Booking(
                room,
                "Иван Петров",
                new DateTime(2026, 7, 1),
                new DateTime(2026, 7, 3),
                new RegularPriceStrategy());
            _hotel.AddBooking(booking);
            booking.Cancel();

            Assert.Equal(0, _hotel.ActiveBookingCount);
            Assert.Equal(4, _hotel.AvailableRoomCount);
        }
    }
}
