using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Runtime;
using WeatherApi.Application.Weather.Queries.GetWeatherInfo;

namespace WeatherApi.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WeatherController : ControllerBase
{
    private readonly IMediator mediator;

    public WeatherController(IMediator mediator)
    {
        this.mediator = mediator;
       
    }


    [HttpGet("{cityName}")]

    public async Task<IActionResult> GetWeatherInfo(string cityName)
    {
        if (string.IsNullOrWhiteSpace(cityName))
            return BadRequest();


        var query = new GetWeatherInfoQuery(cityName);
        var result = await mediator.Send(query);

        return Ok(result);
    }

}
