namespace HotelsManager.ViewModels
{
    public class BookingStatusOption
    {
        public BookingStatusOption(string title, BookingStatus? value)
        {
            Title = title;
            Value = value;
        }

        public string Title { get; }
        public BookingStatus? Value { get; }
    }
}
