using System;

namespace HotelsManager
{
    public class AppServices
    {
        public NotificationLog NotificationLog { get; }
        public NotificationManager NotificationManager { get; }
        public RoomFactory RoomFactory { get; }
        public PricingService PricingService { get; }
        public HotelManager HotelManager { get; }
        public BookingService BookingService { get; }

        public AppServices(bool seedDemoData = true)
        {
            NotificationLog = new NotificationLog();

            NotificationManager = new NotificationManager();
            NotificationManager.Subscribe(new EmailNotification(NotificationLog));
            NotificationManager.Subscribe(new SMSNotification(NotificationLog));
            NotificationManager.Subscribe(new PushNotification(NotificationLog));

            RoomFactory = new RoomFactory();
            PricingService = new PricingService();
            HotelManager = new HotelManager(NotificationManager);
            BookingService = new BookingService(HotelManager, PricingService);

            if (seedDemoData)
            {
                DemoData.Seed(HotelManager, BookingService, RoomFactory);
            }
        }
    }
}
