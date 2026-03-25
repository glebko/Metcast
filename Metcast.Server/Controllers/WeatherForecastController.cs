using Metcast.Server.DtoModels;
using Metcast.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace Metcast.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ILogger<WeatherForecastController> _logger;
        private readonly WeatherApiService weatherApiService;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, WeatherApiService weatherApiService)
        {
            _logger = logger;
            this.weatherApiService = weatherApiService;
        }

        [HttpGet("CurrentWeather")]
        public async Task<IActionResult> GetCurrentWeather()
        {
            WeatherApiForecast? forecast = await weatherApiService.GetForecastsAsync();
            if (forecast == null) return NotFound();
            var dto = forecast.AsCurrentWeather();
            return Ok(dto);
        }

        [HttpGet("HourlyForecast")]
        public async Task<IActionResult> GetHourlyForecast()
        {
            WeatherApiForecast? forecast = await weatherApiService.GetForecastsAsync();
            if (forecast == null) return NotFound();
            var dto = forecast.AsComingHoursForecast();
            return Ok(dto);
        }

        [HttpGet("DailyForecast")]
        public async Task<IActionResult> GetDailyForecast()
        {
            WeatherApiForecast? forecast = await weatherApiService.GetForecastsAsync();
            if (forecast == null) return NotFound();
            var dto = forecast.AsDailyForecast(3);
            return Ok(dto);
        }
    }
}
