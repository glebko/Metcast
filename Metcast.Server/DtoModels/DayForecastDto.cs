using Metcast.Server.Services;

namespace Metcast.Server.DtoModels
{
    public class DayForecastDto
    {
        public string date { get; set; } = string.Empty;
        public string conditionIcon { get; set; } = string.Empty;
        public string temperature { get; set; } = string.Empty;
        public string humidity { get; set; } = string.Empty;

        public DayForecastDto(Forecastday weatherApiForecast)
        {
            if (DateTime.TryParse(weatherApiForecast.date, out var d))
            {
                date = d.ToString("dddd, d MMMM");
            }

            conditionIcon = weatherApiForecast.day.condition.icon;
            temperature = weatherApiForecast.day.mintemp_c.AsTemperatureText() + " - " + weatherApiForecast.day.maxtemp_c.AsTemperatureText();
            humidity = weatherApiForecast.day.avghumidity.AsHumidityText();
        }
    }
}
