using Microsoft.Extensions.DependencyInjection;
using WeatherApi.Application.Interfaces;
using WeatherApi.Application.Weather.Queries.GetWeatherInfo;
using WeatherApi.Infrastructure.Services;
using WeatherApi.Application;


var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets<Program>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



builder.Services.AddMediatR(c =>
{
    c.RegisterServicesFromAssembly(typeof(GetWeatherInfoQuery).Assembly);
});


builder.Services.AddHttpClient<IWeatherService, WeatherService>();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
