using ClimateMonitoring.Api.Modules.InsideTemperature.Models;
using ClimateMonitoring.Api.Modules.InsideTemperature.Repositories;

namespace ClimateMonitoring.Api.Modules.InsideTemperature.Services
{
	public class InsideTemperatureService
	{
		private readonly IInsideTemperatureRepository _repository;

		public InsideTemperatureService(IInsideTemperatureRepository repository)
		{
			_repository = repository;
		}

		public bool SaveMeasurement(InsideTemperatureRequest request)
		{
			var measurement = new InsideTemperatureMeasurement(
				Guid.NewGuid(),
				request.deviceId,
				request.type,
				request.location,
				request.value,
				request.unit,
				request.timestamp
			);
			return _repository.Add(measurement);
		}

		public IReadOnlyCollection<InsideTemperatureMeasurement> GetAllMeasurements()
		{
			return _repository.GetAll();
		}
	}
}