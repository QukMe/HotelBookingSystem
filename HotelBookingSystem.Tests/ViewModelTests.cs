using System;
using HotelsManager.ViewModels;

namespace HotelsManager.Tests
{
    public class ViewModelTests
    {
        [Fact]
        public void MainWindowViewModel_ExposesFiveSections()
        {
            var viewModel = new MainWindowViewModel(new AppServices());

            Assert.Equal(5, viewModel.Sections.Count);
            Assert.Equal("Обзор", viewModel.SelectedSection.Title);
            Assert.Same(viewModel.Sections[0].Page, viewModel.CurrentPage);
        }

        [Fact]
        public void MainWindowViewModel_ChangesCurrentPageWhenSectionSelected()
        {
            var viewModel = new MainWindowViewModel(new AppServices());

            viewModel.SelectedSection = viewModel.Sections[3];

            Assert.Equal("Бронирования", viewModel.CurrentPage.Title);
            Assert.Equal("Активные и отменённые брони", viewModel.CurrentPage.Subtitle);
        }

        [Fact]
        public void DashboardViewModel_CalculatesSummary()
        {
            var services = new AppServices();
            var viewModel = new DashboardViewModel(services);

            Assert.Equal(services.HotelManager.Rooms.Count, viewModel.TotalRooms);
            Assert.Equal(services.HotelManager.AvailableRoomCount, viewModel.AvailableRooms);
            Assert.Equal(services.HotelManager.ActiveBookingCount, viewModel.ActiveBookings);
            Assert.True(viewModel.Revenue > 0);
        }

        [Fact]
        public void RelayCommand_ExecutesAndRespectsCanExecute()
        {
            var executed = 0;
            var command = new RelayCommand(
                _ => executed++,
                _ => executed < 1);

            Assert.True(command.CanExecute(null));
            command.Execute(null);
            Assert.Equal(1, executed);
            Assert.False(command.CanExecute(null));
        }

        [Fact]
        public void RelayCommand_RejectsNullExecute()
        {
            Assert.Throws<ArgumentNullException>(() => new RelayCommand(null!));
        }
    }
}
