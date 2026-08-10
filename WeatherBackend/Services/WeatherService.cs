using System.Text.Json;
using WeatherBackend.Models;

namespace WeatherBackend.Services
{
    public interface IWeatherService
    {
        Task<WeatherDashboardDto> GetMoscowWeatherAsync();
    }

    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private const string ApiKey = "fa8b3df74d4042b9aa7135114252304";
        private const string MoscowCoordinates = "55.7558,37.6173";

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WeatherDashboardDto> GetMoscowWeatherAsync()
        {
            var url = $"http://api.weatherapi.com/v1/forecast.json?key={ApiKey}&q={MoscowCoordinates}&days=3";
            
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonString);
            var root = doc.RootElement;

            var result = new WeatherDashboardDto();

            var current = root.GetProperty("current");
            result.Current = new CurrentWeatherDto
            {
                City = root.GetProperty("location").GetProperty("name").GetString() ?? "Москва",
                TempC = current.GetProperty("temp_c").GetDouble(),
                FeelsLikeC = current.GetProperty("feelslike_c").GetDouble(),
                ConditionText = current.GetProperty("condition").GetProperty("text").GetString() ?? "",
                ConditionIcon = current.GetProperty("condition").GetProperty("icon").GetString() ?? "",
                WindKph = current.GetProperty("wind_kph").GetDouble(),
                Humidity = current.GetProperty("humidity").GetInt32()
            };

            var forecastDays = root.GetProperty("forecast").GetProperty("forecastday");

            foreach (var day in forecastDays.EnumerateArray())
            {
                var dayInfo = day.GetProperty("day");
                result.Daily.Add(new DailyForecastDto
                {
                    Date = day.GetProperty("date").GetString() ?? "",
                    MaxTempC = dayInfo.GetProperty("maxtemp_c").GetDouble(),
                    MinTempC = dayInfo.GetProperty("mintemp_c").GetDouble(),
                    ConditionText = dayInfo.GetProperty("condition").GetProperty("text").GetString() ?? "",
                    ConditionIcon = dayInfo.GetProperty("condition").GetProperty("icon").GetString() ?? ""
                });
            }

            var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            
            if (forecastDays.GetArrayLength() > 0)
            {
                var todayHours = forecastDays[0].GetProperty("hour");
                foreach (var hour in todayHours.EnumerateArray())
                {
                    long hourEpoch = hour.GetProperty("time_epoch").GetInt64();
                    if (hourEpoch >= nowEpoch - 3600)
                    {
                        result.Hourly.Add(MapHourlyDto(hour));
                    }
                }
            }

            if (forecastDays.GetArrayLength() > 1)
            {
                var tomorrowHours = forecastDays[1].GetProperty("hour");
                foreach (var hour in tomorrowHours.EnumerateArray())
                {
                    result.Hourly.Add(MapHourlyDto(hour));
                }
            }

            return result;
        }

        private static HourlyForecastDto MapHourlyDto(JsonElement hourElement)
        {
            return new HourlyForecastDto
            {
                Time = hourElement.GetProperty("time").GetString() ?? "",
                TempC = hourElement.GetProperty("temp_c").GetDouble(),
                ConditionText = hourElement.GetProperty("condition").GetProperty("text").GetString() ?? "",
                ConditionIcon = hourElement.GetProperty("condition").GetProperty("icon").GetString() ?? ""
            };
        }
    }
}