using Metcast.Server.Services;

namespace Metcast.Server.DtoModels
{
    public class WeatherCurrentDto
    {
        public string date { get; set; } = string.Empty;
        public string conditionIcon { get; set; } = string.Empty;
        public string temperature { get; set; } = string.Empty;
        public string feelsLike { get; set; } = string.Empty;
        public string pressure { get; set; } = string.Empty;
        public string humidity { get; set; } = string.Empty;

        public WeatherCurrentDto(Current weatherApiForecast)
        {
            if (DateTime.TryParse(weatherApiForecast.last_updated, out var d))
            {
                date = d.ToString("F");
            }

            conditionIcon = weatherApiForecast.condition.icon;
            temperature = weatherApiForecast.temp_c.AsTemperatureText();
            feelsLike = weatherApiForecast.feelslike_c.AsTemperatureText();
            pressure = weatherApiForecast.pressure_in.AsPressureMmHg();
            humidity = weatherApiForecast.humidity.AsHumidityText();
        }
    }
}
