using ClimateMonitoring.Api.Modules.InsideTemperature.Models;

namespace ClimateMonitoring.Api.Modules.InsideTemperature.Repositories
{
    public interface IInsideTemperatureRepository
    {
        bool Add(InsideTemperatureMeasurement measurement);
        IReadOnlyCollection<InsideTemperatureMeasurement> GetAll();
    }
}