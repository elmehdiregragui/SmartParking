using SmartParkingApp.Services;
using SmartParkingApp.Views;

namespace SmartParkingApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new MapPage());
            _ = InitAppAsync();
        }

        private async Task InitAppAsync()
        {
            await ParkingService.InitializeAsync();
        }
    }
}