
using ClimateMonitoring.Api.Modules.InsideHumidity.Models;
using ClimateMonitoring.Api.Modules.InsideHumidity.Services;

namespace ClimateMonitoring.Api.Modules.InsideHumidity.Endpoints;

public static class InsideHumidityEndpoints
{
    public static void MapInsideHumidity(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/inside/humidity");

        group.MapPost("", (InsideHumidityRequest request, IInsideHumidityService service) =>
        {
            var errors = service.AddInsideHumidity(request);

            if (errors.Count > 0)
                return Results.BadRequest(errors);

            return Results.Created("/api/measurements/inside/humidity", request);
        });

        group.MapGet("", (IInsideHumidityService service) =>
        {
            var latest = service.GetLatestInsideHumidity();

            if (latest is null)
                return Results.NotFound();

            return Results.Ok(latest);
        });
    }
}

