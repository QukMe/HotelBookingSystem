using System;

namespace HotelsManager.Tests
{
    public class RoomFactoryTests
    {
        private readonly RoomFactory _factory = new RoomFactory();

        [Theory]
        [InlineData(RoomType.Standard, typeof(StandardRoom))]
        [InlineData(RoomType.Deluxe, typeof(DeluxeRoom))]
        [InlineData(RoomType.Suite, typeof(Suite))]
        [InlineData(RoomType.Family, typeof(FamilyRoom))]
        public void CreateRoom_ReturnsExpectedImplementation(RoomType type, Type expectedType)
        {
            var room = _factory.CreateRoom(type, "101");

            Assert.IsType(expectedType, room);
            Assert.Equal(type, room.Type);
            Assert.Equal("101", room.RoomNumber);
        }

        [Fact]
        public void CreateStandardRoom_ReturnsStandardRoom()
        {
            var room = _factory.CreateStandardRoom("101");

            Assert.IsType<StandardRoom>(room);
            Assert.Equal(RoomType.Standard, room.Type);
        }

        [Fact]
        public void CreateDeluxeRoom_ReturnsDeluxeRoom()
        {
            var room = _factory.CreateDeluxeRoom("201");

            Assert.IsType<DeluxeRoom>(room);
            Assert.Equal(RoomType.Deluxe, room.Type);
        }

        [Fact]
        public void CreateSuite_ReturnsSuite()
        {
            var room = _factory.CreateSuite("301");

            Assert.IsType<Suite>(room);
            Assert.Equal(RoomType.Suite, room.Type);
        }

        [Fact]
        public void CreateFamilyRoom_ReturnsFamilyRoom()
        {
            var room = _factory.CreateFamilyRoom("401");

            Assert.IsType<FamilyRoom>(room);
            Assert.Equal(RoomType.Family, room.Type);
        }

        [Fact]
        public void CreateRoom_RejectsUnknownType()
        {
            var unknownType = (RoomType)99;

            Assert.Throws<ArgumentOutOfRangeException>(() => _factory.CreateRoom(unknownType, "101"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void CreateRoom_RejectsEmptyRoomNumber(string roomNumber)
        {
            Assert.Throws<ArgumentException>(() => _factory.CreateRoom(RoomType.Standard, roomNumber));
        }

        [Fact]
        public void CreateRoom_RejectsNullRoomNumber()
        {
            Assert.Throws<ArgumentException>(() => _factory.CreateRoom(RoomType.Standard, null!));
        }

        [Fact]
        public void CreateRoom_TrimsRoomNumber()
        {
            var room = _factory.CreateRoom(RoomType.Standard, "  101  ");

            Assert.Equal("101", room.RoomNumber);
        }

        [Fact]
        public void CreateRoom_DoesNotCacheInstances()
        {
            var first = _factory.CreateRoom(RoomType.Standard, "101");
            var second = _factory.CreateRoom(RoomType.Standard, "101");

            Assert.NotSame(first, second);
        }
    }
}
