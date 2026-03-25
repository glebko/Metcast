using Metcast.Server.DtoModels;

namespace Metcast.Server.Services
{
    public class WeatherApiService
    {
        private readonly HttpClient _httpClient;

        public WeatherApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WeatherApiForecast?> GetForecastsAsync()
        {
            const string requestString = "v1/forecast.json?key=fa8b3df74d4042b9aa7135114252304&q=moscow&days=4&lang=ru";
            try
            {
                var forecast = await _httpClient.GetFromJsonAsync<WeatherApiForecast>(requestString);
                return forecast;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
