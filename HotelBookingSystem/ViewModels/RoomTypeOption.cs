namespace HotelsManager.ViewModels
{
    public class RoomTypeOption
    {
        public RoomTypeOption(string title, RoomType? value)
        {
            Title = title;
            Value = value;
        }

        public string Title { get; }
        public RoomType? Value { get; }
    }
}
