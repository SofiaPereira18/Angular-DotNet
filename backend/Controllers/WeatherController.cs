using Microsoft.AspNetCore.Mvc;
using WeatherProject.Services;
using WeatherProject.Models;

namespace WeatherProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : Controller
{
    private readonly WeatherService _weatherService;

    public WeatherController(WeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<WeatherForecast>> Get()
    {
        var result = _weatherService.GetForecasts();
        return Ok(result);
    }
}