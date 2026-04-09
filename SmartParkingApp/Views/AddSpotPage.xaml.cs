using SmartParkingApp.Models;
using SmartParkingApp.Services;
using Microsoft.Maui.Devices.Sensors;
using System.Globalization;

namespace SmartParkingApp.Views;

public partial class AddSpotPage : ContentPage
{
    private const double MontrealMinLatitude = 45.40;
    private const double MontrealMaxLatitude = 45.70;
    private const double MontrealMinLongitude = -73.95;
    private const double MontrealMaxLongitude = -73.45;

    public AddSpotPage()
    {
        InitializeComponent();
    }

    private bool IsInMontreal(double latitude, double longitude)
    {
        return latitude >= MontrealMinLatitude &&
               latitude <= MontrealMaxLatitude &&
               longitude >= MontrealMinLongitude &&
               longitude <= MontrealMaxLongitude;
    }

    private async void OnSaveSpotClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(LatitudeEntry.Text) ||
            string.IsNullOrWhiteSpace(LongitudeEntry.Text))
        {
            await DisplayAlert("Erreur", "Veuillez remplir tous les champs.", "OK");
            return;
        }

        if (!double.TryParse(LatitudeEntry.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double latitude) ||
            !double.TryParse(LongitudeEntry.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double longitude))
        {
            await DisplayAlert("Erreur", "Veuillez entrer des coordonnées valides.", "OK");
            return;
        }

        if (latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
        {
            await DisplayAlert("Erreur", "Latitude ou longitude hors limites.", "OK");
            return;
        }

        if (!IsInMontreal(latitude, longitude))
        {
            await DisplayAlert("Erreur", "La position doit être située dans la zone de Montréal seulement.", "OK");
            return;
        }

        ParkingSpot newSpot = new ParkingSpot
        {
            Latitude = latitude,
            Longitude = longitude,
            Address = $"Ajoutée le {DateTime.Now:dd/MM/yyyy HH:mm}",
            IsAvailable = true,
            TimeReported = DateTime.Now
        };

        await ParkingService.AddSpotAsync(newSpot);

        await DisplayAlert("Succès", "La place a été enregistrée.", "OK");
        await Navigation.PopAsync();
    }

    private async void OnUseLocationClicked(object sender, EventArgs e)
    {
        try
        {
            var location = await Geolocation.GetLastKnownLocationAsync();

            if (location == null)
            {
                var request = new GeolocationRequest(GeolocationAccuracy.High, TimeSpan.FromSeconds(10));
                location = await Geolocation.GetLocationAsync(request);
            }

            if (location != null)
            {
                LatitudeEntry.Text = location.Latitude.ToString(CultureInfo.InvariantCulture);
                LongitudeEntry.Text = location.Longitude.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                await DisplayAlert("Info", "Position non disponible sur cet appareil.", "OK");
            }
        }
        catch
        {
            await DisplayAlert("Info", "Le GPS ne fonctionne pas sur cet émulateur. Utilise une position simulée ou saisis les coordonnées manuellement.", "OK");
        }
    }
}