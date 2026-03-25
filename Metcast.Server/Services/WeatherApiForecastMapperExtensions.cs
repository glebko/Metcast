using Metcast.Server.DtoModels;

namespace Metcast.Server.Services
{
    public static class WeatherApiForecastMapperExtensions
    {
        public static WeatherCurrentDto AsCurrentWeather(this WeatherApiForecast weatherApiForecast)
        {
            return new WeatherCurrentDto(weatherApiForecast.current);
        }

        private static Forecastday? FindForecastDay(WeatherApiForecast weatherApiForecast, DateTime aDay)
        {
            var dayForecast = weatherApiForecast.forecast.forecastday
                .SingleOrDefault(day => DateTime.TryParse(day.date, out var aDate) && aDate == aDay.Date);
            return dayForecast;
        }

        private static IEnumerable<HourForecastDto> GetHoursMapOfTheDay(WeatherApiForecast weatherApiForecast, DateTime aDay, bool allHours)
        {
            var dayForecast = FindForecastDay(weatherApiForecast, aDay);
            if (dayForecast != null)
            {
                return dayForecast.hour
                    .Where(hour => DateTime.TryParse(hour.time, out var t) && (allHours || t.Hour >= aDay.Hour))
                    .Select(hour => new HourForecastDto(hour));
            }
            return [];
        }

        public static ComingHoursForecastDto AsComingHoursForecast(this WeatherApiForecast weatherApiForecast)
        {
            ComingHoursForecastDto forecast = new();
            var now = DateTime.Now;


            forecast.today = [.. GetHoursMapOfTheDay(weatherApiForecast, now, false)];
            forecast.tomorrow = [.. GetHoursMapOfTheDay(weatherApiForecast, now.AddDays(1), true)];

            return forecast;
        }

        public static IEnumerable<DayForecastDto> AsDailyForecast(this WeatherApiForecast weatherApiForecast, int daysCount)
        {
            var now = DateTime.Now;

            for (int i = 0; i < daysCount; i++)
            {
                var selectDate = now.AddDays(i);

                var dayForecast = FindForecastDay(weatherApiForecast, selectDate);
                if (dayForecast != null)
                {
                    yield return new DayForecastDto(dayForecast);
                }
            }
        }
    }
}
