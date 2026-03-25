namespace Metcast.Server.Services
{
    public static class WeatherVariablesExtensions
    {
        public static string AsPressureMmHg(this float temperatureValue)
            => $"{(int)(temperatureValue * 25.4)} мм рт.ст.";
        public static string AsTemperatureText(this float temperatureValue)
            => $"{(temperatureValue >= 0 ? "+" : "")}{(int)temperatureValue}\u00B0C";
        public static string AsHumidityText(this int humidityValue)
            => $"{humidityValue}%";
    }
}
