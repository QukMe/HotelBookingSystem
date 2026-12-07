namespace HotelsManager.ViewModels
{
    public class NavigationItem
    {
        public NavigationItem(string title, string icon, PageViewModel page)
        {
            Title = title;
            Icon = icon;
            Page = page;
        }

        public string Title { get; }
        public string Icon { get; }
        public PageViewModel Page { get; }
    }
}
