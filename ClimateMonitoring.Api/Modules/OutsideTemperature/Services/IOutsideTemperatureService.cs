using ClimateMonitoring.Api.Modules.OutsideTemperature.Models;

namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Services;

public interface IOutsideTemperatureService
{
    IReadOnlyList<string> AddOutsideTemperature(OutsideTemperatureRequest outsideTemperatureRequest);
    OutsideTemperatureResponseDto? GetLatestOutsideTemperature();
}
