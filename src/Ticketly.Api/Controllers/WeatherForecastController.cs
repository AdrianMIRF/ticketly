using Microsoft.AspNetCore.Mvc;

namespace Ticketly.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => 
        {
            DateOnly date = DateOnly.FromDateTime(DateTime.Now.AddDays(index));
            int temperatureC = Random.Shared.Next(-20, 55);
            string summary = GetSummaryBasedOnTemperature(temperatureC);

            return new WeatherForecast {
                Date = date,
                TemperatureC = temperatureC,
                Summary = summary
            };
        })
        .ToArray();
    }

    private static string GetSummaryBasedOnTemperature(int temperatureC) {
        switch (temperatureC) {
            case < 0: return "Freezing";
            case < 10: return "Chilly";
            case < 20: return "Mild";
            case < 30: return "Warm";
            case >= 30: return "Hot";
        }
    }
}
