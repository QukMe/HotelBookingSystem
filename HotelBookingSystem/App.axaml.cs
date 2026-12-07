using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using HotelsManager.ViewModels;

namespace HotelsManager
{
    public partial class App : Application
    {
        public AppServices Services { get; private set; } = null!;

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                Services = new AppServices();
                var viewModel = new MainWindowViewModel(Services);
                desktop.MainWindow = new MainWindow
                {
                    DataContext = viewModel
                };

                Dispatcher.UIThread.UnhandledException += (_, args) =>
                {
                    args.Handled = true;
                    viewModel.ShowUnexpectedError(args.Exception);
                };
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
