
using ClimateMonitoring.Api.Modules.InsideHumidity.Models;

namespace ClimateMonitoring.Api.Modules.InsideHumidity.Services;

public interface IInsideHumidityService
{
    IReadOnlyList<string> AddInsideHumidity(InsideHumidityRequest request);
    InsideHumidityResponse? GetLatestInsideHumidity();
}

