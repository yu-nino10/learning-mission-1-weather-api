using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace Controllers;

[ApiController]
[Route("/api/weather")]
public class WeatherController : ControllerBase
{
    [HttpGet("/{city}")]
    public Weatherinfo GetWeatherOfCity(string city)
    {

        if (city.Equals("Tokyo"))
        {
            return new Weatherinfo
            {
                City = "Tokyo",
                Temperature = "25",
                Condition = "晴れ"
            };
        }
        else if (city.Equals("Osaka"))
        {
            return new Weatherinfo
            {
                City = "Osaka",
                Temperature = "22",
                Condition = "曇り"
            };
        }
        else if (city.Equals("Fukuoka"))
        {
            return new Weatherinfo
            {
                City = "Fukuoka",
                Temperature = "20",
                Condition = "雨"
            };
        }
        else
        {
            return new Weatherinfo();
        }

    }
    
}