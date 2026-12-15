using ClimateMonitoring.Api.Modules.InsideTemperature.Models;

namespace ClimateMonitoring.Api.Modules.InsideTemperature.Repositories;

public class InsideTemperatureRepository : IInsideTemperatureRepository
{
    private readonly List<InsideTemperatureMeasurement> _measurements = [];

    public bool Add(InsideTemperatureMeasurement measurement)
    {
        if (measurement == null)
		{
			return false;
		}

		_measurements.Add(measurement);
        return true;
    }

    public IReadOnlyCollection<InsideTemperatureMeasurement> GetAll()
    {
        return _measurements.AsReadOnly();
    }
}