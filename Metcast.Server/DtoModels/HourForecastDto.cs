using Metcast.Server.Services;

namespace Metcast.Server.DtoModels
{
    public class HourForecastDto
    {
        public string time { get; set; } = string.Empty;
        public string conditionIcon { get; set; } = string.Empty;
        public string temperature { get; set; } = string.Empty;
        public string pressure { get; set; } = string.Empty;
        public string humidity { get; set; } = string.Empty;

        public HourForecastDto(Hour weatherApiForecast)
        {
            if (DateTime.TryParse(weatherApiForecast.time, out var t))
            {
                time = t.ToString("HH:mm");
            }

            conditionIcon = weatherApiForecast.condition.icon;
            temperature = weatherApiForecast.temp_c.AsTemperatureText();
            pressure = weatherApiForecast.pressure_in.AsPressureMmHg();
            humidity = weatherApiForecast.humidity.AsHumidityText();
        }
    }
}
