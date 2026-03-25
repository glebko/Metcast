namespace Metcast.Server.DtoModels
{
    public class ComingHoursForecastDto
    {
        public HourForecastDto[] today { get; set; } = [];
        public HourForecastDto[] tomorrow { get; set; } = [];
    }
}
