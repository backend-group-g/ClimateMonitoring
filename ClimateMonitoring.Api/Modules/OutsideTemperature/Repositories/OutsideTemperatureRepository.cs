using ClimateMonitoring.Api.Modules.OutsideTemperature.Models;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;

namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Repositories;

public class OutsideTemperatureRepository : IOutsideTemperatureRepository
{
    private OutsideTemperatureResponseDto? _latestOutsideTemperature;
    public void AddOutsideTemperature(OutsideTemperatureResponseDto outsideTemperature)
    {

        if (_latestOutsideTemperature is null || DateTimeOffset.Parse(outsideTemperature.Timestamp) >= DateTimeOffset.Parse(_latestOutsideTemperature.Timestamp))
        {
            _latestOutsideTemperature = outsideTemperature;
        }
    }

    public OutsideTemperatureResponseDto? GetLatestOutsideTemperature()
    {
        return _latestOutsideTemperature;
    }
}
