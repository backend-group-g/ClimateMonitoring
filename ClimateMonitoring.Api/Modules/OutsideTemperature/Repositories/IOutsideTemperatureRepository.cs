using ClimateMonitoring.Api.Modules.OutsideTemperature.Models;

namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Repositories;


public interface IOutsideTemperatureRepository
{
    void AddOutsideTemperature(OutsideTemperatureResponseDto outsideTemperature);
    OutsideTemperatureResponseDto? GetLatestOutsideTemperature();
}
