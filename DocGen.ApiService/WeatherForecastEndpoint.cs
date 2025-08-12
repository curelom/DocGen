using DocGen.ApiService;
using FastEndpoints;
using Microsoft.AspNetCore.Http; // Needed for HttpResponse

public class WeatherForecastEndpoint : EndpointWithoutRequest<WeatherForecast[]>
{
    public override void Configure()
    {
        Get("/weatherforecast");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Returns a weather forecast.";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        string[] summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];
        var forecast = Enumerable.Range(1, 5).Select(index =>
            new WeatherForecast(
                DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                Random.Shared.Next(-20, 55),
                summaries[Random.Shared.Next(summaries.Length)]
            )).ToArray();
        await HttpContext.Response.SendAsync(forecast, cancellation: ct);
    }
}

// NOTE: If you experience issues, ensure you are using the latest version of FastEndpoints and check the documentation for any breaking changes.
