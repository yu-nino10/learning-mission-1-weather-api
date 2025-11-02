using Microsoft.AspNetCore.Mvc;
using Models;

namespace Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    private static readonly Dictionary<string, WeatherInfo> WeatherData = new()
    {
        ["Tokyo"] = new() { City = "Tokyo", Temperature = 25, Condition = "晴れ" },
        ["Osaka"] = new() { City = "Osaka",Temperature = 22,Condition = "曇り" },
        ["Fukuoka"] = new() { City = "Fukuoka", Temperature = 20, Condition = "雨" }
    };

    [HttpGet("{city}")]
    public ActionResult<WeatherInfo> GetWeatherOfCity(string city)
    {
        if (WeatherData.TryGetValue(city, out var weather))
        {
            return Ok(weather);
        }
        else
        {
            return NotFound(new { message = $"都市 '{city}' のデータが見つかりません" });
        }
    }
}