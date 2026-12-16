using ClimateMonitoring.Api.Modules.InsideTemperature.Models;
using ClimateMonitoring.Api.Modules.InsideTemperature.Services;

namespace ClimateMonitoring.Api.Modules.InsideTemperature.Endpoints
{
	public static class InsideTemperatureEndpoint
	{
		public static IEndpointRouteBuilder MapInsideTemperature(
				this IEndpointRouteBuilder endpoints)
		{
			var group = endpoints.MapGroup("/api/temperature/inside");

			group.MapGet("/", GetTemperature);
			group.MapPost("/", SaveTemperature);

			return endpoints;
		}

		private static IResult GetTemperature(
			InsideTemperatureService service)
		{
			return Results.Ok(service.GetAllMeasurements().LastOrDefault());
		}
		private static IResult SaveTemperature(
			InsideTemperatureRequest request,
			InsideTemperatureService service)
		{
			var success = service.SaveMeasurement(request);

			if (success)
			{
				return Results.Ok();
			}
			else
			{
				return Results.BadRequest();
			}
		}
	}
}