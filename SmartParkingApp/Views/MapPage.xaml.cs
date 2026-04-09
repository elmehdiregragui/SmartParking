using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Maps;
using SmartParkingApp.Models;
using SmartParkingApp.Services;

namespace SmartParkingApp.Views;

public partial class MapPage : ContentPage
{
    private const double MontrealMinLatitude = 45.40;
    private const double MontrealMaxLatitude = 45.70;
    private const double MontrealMinLongitude = -73.95;
    private const double MontrealMaxLongitude = -73.45;

    public MapPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        LoadSpots();
        await MoveMapToBestLocation();
    }

    private bool IsInMontreal(double latitude, double longitude)
    {
        return latitude >= MontrealMinLatitude &&
               latitude <= MontrealMaxLatitude &&
               longitude >= MontrealMinLongitude &&
               longitude <= MontrealMaxLongitude;
    }

    private async void LoadSpots()
    {
        ParkingMap.Pins.Clear();

        var spots = ParkingService.GetAllSpots();

        foreach (var spot in spots)
        {
            double? distance = await GetDistanceFromUserAsync(spot.Latitude, spot.Longitude);

            string distanceText = distance.HasValue
                ? (distance < 1
                    ? $"{distance.Value * 1000:F0} m"
                    : $"{distance.Value:F2} km")
                : "Distance inconnue";

            var pin = new Pin
            {
                Label = $"Place #{spot.Id}",
                Address = $"Ajoutée le {spot.TimeReported:dd/MM/yyyy HH:mm}\nDistance : {distanceText}",
                Type = PinType.Place,
                Location = new Location(spot.Latitude, spot.Longitude)
            };

            pin.MarkerClicked += async (s, e) =>
            {
                e.HideInfoWindow = false;

                bool confirm = await DisplayAlert(
                    "Suppression",
                    $"Voulez-vous supprimer la place #{spot.Id} ?",
                    "Oui",
                    "Non");

                if (confirm)
                {
                    await ParkingService.RemoveSpotAsync(spot.Id);
                    LoadSpots();
                    await MoveMapToBestLocation();
                }
            };

            ParkingMap.Pins.Add(pin);
        }
    }

    private async Task MoveMapToBestLocation()
    {
        var spots = ParkingService.GetAllSpots();

        if (spots.Count > 0)
        {
            var lastSpot = spots.Last();

            ParkingMap.MoveToRegion(
                MapSpan.FromCenterAndRadius(
                    new Location(lastSpot.Latitude, lastSpot.Longitude),
                    Distance.FromKilometers(2)));

            return;
        }

        try
        {
            var location = await Geolocation.GetLastKnownLocationAsync();

            if (location == null)
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                location = await Geolocation.GetLocationAsync(request);
            }

            if (location != null)
            {
                ParkingMap.MoveToRegion(
                    MapSpan.FromCenterAndRadius(
                        new Location(location.Latitude, location.Longitude),
                        Distance.FromKilometers(2)));
            }
            else
            {
                MoveToDefaultLocation();
            }
        }
        catch
        {
            MoveToDefaultLocation();
        }
    }

    private void MoveToDefaultLocation()
    {
        ParkingMap.MoveToRegion(
            MapSpan.FromCenterAndRadius(
                new Location(45.5017, -73.5673),
                Distance.FromKilometers(10)));
    }

    private async void OnAddSpotClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddSpotPage());
    }

    private async void OnViewSpotsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SpotsListPage());
    }

    private async void OnAddSpotAtCenterClicked(object sender, EventArgs e)
    {
        if (ParkingMap.VisibleRegion == null)
        {
            await DisplayAlert("Info", "La carte n'est pas encore prête.", "OK");
            return;
        }

        var center = ParkingMap.VisibleRegion.Center;

        if (!IsInMontreal(center.Latitude, center.Longitude))
        {
            await DisplayAlert("Erreur", "Seulement Montréal est autorisé.", "OK");
            return;
        }

        bool confirm = await DisplayAlert(
            "Ajouter une place",
            $"Latitude : {center.Latitude:F6}\nLongitude : {center.Longitude:F6}",
            "Oui",
            "Non");

        if (!confirm)
            return;

        var newSpot = new ParkingSpot
        {
            Latitude = center.Latitude,
            Longitude = center.Longitude,
            Address = $"Ajoutée le {DateTime.Now:dd/MM/yyyy HH:mm}",
            IsAvailable = true,
            TimeReported = DateTime.Now
        };

        await ParkingService.AddSpotAsync(newSpot);
        LoadSpots();

        ParkingMap.MoveToRegion(
            MapSpan.FromCenterAndRadius(
                new Location(newSpot.Latitude, newSpot.Longitude),
                Distance.FromMeters(300)));

        await DisplayAlert("Succès", "Place ajoutée à Montréal.", "OK");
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
}