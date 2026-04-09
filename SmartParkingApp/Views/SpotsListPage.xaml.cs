using SmartParkingApp.Services;
using Microsoft.Maui.Devices.Sensors;

namespace SmartParkingApp.Views;

public partial class SpotsListPage : ContentPage
{
    public SpotsListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadSpots();
    }

    private async Task LoadSpots()
    {
        var spots = ParkingService.GetAllSpots();

        var listWithDistance = new List<object>();

        foreach (var spot in spots)
        {
            double? distance = await GetDistanceFromUserAsync(spot.Latitude, spot.Longitude);

            string distanceText = distance.HasValue
                ? (distance < 1
                    ? $"{distance.Value * 1000:F0} m"
                    : $"{distance.Value:F2} km")
                : "Distance inconnue";

            listWithDistance.Add(new
            {
                spot.Id,
                spot.Latitude,
                spot.Longitude,
                spot.TimeReported,
                Distance = distanceText
            });
        }

        SpotsCollectionView.ItemsSource = listWithDistance;
    }

    private async Task<double?> GetDistanceFromUserAsync(double latitude, double longitude)
    {
        try
        {
            var userLocation = await Geolocation.GetLastKnownLocationAsync();

            if (userLocation == null)
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                userLocation = await Geolocation.GetLocationAsync(request);
            }

            if (userLocation == null)
                return null;

            var parkingLocation = new Location(latitude, longitude);

            double distanceInKm = Location.CalculateDistance(
                userLocation,
                parkingLocation,
                DistanceUnits.Kilometers);

            return distanceInKm;
        }
        catch
        {
            return null;
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter != null)
        {
            int id = Convert.ToInt32(button.CommandParameter);

            bool confirm = await DisplayAlert(
                "Suppression",
                $"Voulez-vous supprimer la place #{id} ?",
                "Oui",
                "Non");

            if (confirm)
            {
                await ParkingService.RemoveSpotAsync(id);
                await LoadSpots();
            }
        }
    }
}