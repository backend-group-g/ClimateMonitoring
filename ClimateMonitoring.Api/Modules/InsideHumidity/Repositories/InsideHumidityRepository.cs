
using ClimateMonitoring.Api.Modules.InsideHumidity.Models;

namespace ClimateMonitoring.Api.Modules.InsideHumidity.Repositories;

public class InsideHumidityRepository : IInsideHumidityRepository
{
    private InsideHumidityResponse? _latest;

    public void Save(InsideHumidityResponse measurement)
        => _latest = measurement;

    public InsideHumidityResponse? GetLatest()
        => _latest;
}

