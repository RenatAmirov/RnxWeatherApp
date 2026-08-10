namespace WeatherBackend.Models
{
    public class WeatherDashboardDto
    {
        public CurrentWeatherDto Current { get; set; } = new();
        public List<HourlyForecastDto> Hourly { get; set; } = new();
        public List<DailyForecastDto> Daily { get; set; } = new();
    }

    public class CurrentWeatherDto
    {
        public string City { get; set; } = "Москва";
        public double TempC { get; set; }
        public double FeelsLikeC { get; set; }
        public string ConditionText { get; set; } = string.Empty;
        public string ConditionIcon { get; set; } = string.Empty;
        public double WindKph { get; set; }
        public int Humidity { get; set; }
    }

    public class HourlyForecastDto
    {
        public string Time { get; set; } = string.Empty;
        public double TempC { get; set; }
        public string ConditionIcon { get; set; } = string.Empty;
        public string ConditionText { get; set; } = string.Empty;
    }

    public class DailyForecastDto
    {
        public string Date { get; set; } = string.Empty;
        public double MaxTempC { get; set; }
        public double MinTempC { get; set; }
        public string ConditionText { get; set; } = string.Empty;
        public string ConditionIcon { get; set; } = string.Empty;
    }
}