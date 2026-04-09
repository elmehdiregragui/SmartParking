using System.Text.Json;
using SmartParkingApp.Models;

namespace SmartParkingApp.Services
{
    public static class SpotStorageService
    {
        private static readonly string FilePath =
            Path.Combine(FileSystem.AppDataDirectory, "spots.json");

        public static async Task SaveSpotsAsync(List<ParkingSpot> spots)
        {
            var json = JsonSerializer.Serialize(spots);
            await File.WriteAllTextAsync(FilePath, json);
        }

        public static async Task<List<ParkingSpot>> LoadSpotsAsync()
        {
            if (!File.Exists(FilePath))
                return new List<ParkingSpot>();

            var json = await File.ReadAllTextAsync(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<ParkingSpot>();

            return JsonSerializer.Deserialize<List<ParkingSpot>>(json) ?? new List<ParkingSpot>();
        }
    }
}