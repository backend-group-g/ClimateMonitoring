using ClimateMonitoring.Api.Modules.OutsideTemperature.Models;
using ClimateMonitoring.Api.Modules.OutsideTemperature.Services;
using System.Diagnostics.Metrics;

namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Endpoints;

public static class OutsideTemperatureEndpoints
{
    public static void MapOutsideTemperature(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/temperature/outside");

        group.MapPost("", (OutsideTemperatureRequest request, IOutsideTemperatureService service) =>
        {
            service.AddOutsideTemperature(request);
           
            return Results.Created("/api/temperature/outside/latest", request);
        });

        group.MapGet("latest", (IOutsideTemperatureService service) =>
        {
            var latestTemperature = service.GetLatestOutsideTemperature();
            if (latestTemperature is null)
            {
                return Results.NotFound();
            }
            return Results.Ok(latestTemperature);
        });
    }
}
