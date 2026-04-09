using SmartParkingApp.Models;

namespace SmartParkingApp.Services
{
    public static class ParkingService
    {
        private static List<ParkingSpot> parkingSpots = new();
        private static int nextId = 1;

        public static async Task InitializeAsync()
        {
            parkingSpots = await SpotStorageService.LoadSpotsAsync();

            if (parkingSpots.Any())
            {
                nextId = parkingSpots.Max(s => s.Id) + 1;
            }
        }

        public static List<ParkingSpot> GetAllSpots()
        {
            return parkingSpots;
        }

        public static async Task AddSpotAsync(ParkingSpot spot)
        {
            spot.Id = nextId++;
            parkingSpots.Add(spot);
            await SpotStorageService.SaveSpotsAsync(parkingSpots);
        }

        public static async Task RemoveSpotAsync(int id)
        {
            var spot = parkingSpots.FirstOrDefault(s => s.Id == id);

            if (spot != null)
            {
                parkingSpots.Remove(spot);
                await SpotStorageService.SaveSpotsAsync(parkingSpots);
            }
        }
    }
}