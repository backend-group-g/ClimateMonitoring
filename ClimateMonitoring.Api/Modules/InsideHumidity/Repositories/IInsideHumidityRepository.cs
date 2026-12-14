
using ClimateMonitoring.Api.Modules.InsideHumidity.Models;

namespace ClimateMonitoring.Api.Modules.InsideHumidity.Repositories;

public interface IInsideHumidityRepository
{
    void Save(InsideHumidityResponse measurement);
    InsideHumidityResponse? GetLatest();
}
