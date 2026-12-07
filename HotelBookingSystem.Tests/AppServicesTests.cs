namespace HotelsManager.Tests
{
    public class AppServicesTests
    {
        [Fact]
        public void Constructor_WiresAllServicesAndDemoData()
        {
            var services = new AppServices();

            Assert.Equal(12, services.HotelManager.Rooms.Count);
            Assert.Equal(3, services.NotificationManager.Subscriptions.Count);
            Assert.Equal(3, services.HotelManager.ActiveBookingCount);
            Assert.NotEmpty(services.NotificationLog.Entries);
            Assert.NotNull(services.RoomFactory);
            Assert.NotNull(services.PricingService);
            Assert.NotNull(services.BookingService);
        }
    }
}
