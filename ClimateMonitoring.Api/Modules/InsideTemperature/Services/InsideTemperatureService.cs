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

			if (request.Timestamp == null)
			{
				return false;
			}

			if (request.Value == null)
			{
				return false;
			}

			var measurement = new InsideTemperatureMeasurement(
				Guid.NewGuid(),
				request.DeviceId,
				request.Type,
				request.Location,
				request.Value.Value,
				request.Unit,
				request.Timestamp.Value
			);
			return _repository.Add(measurement);
		}

		public IReadOnlyCollection<InsideTemperatureMeasurement> GetAllMeasurements()
		{
			return _repository.GetAll();
		}
	}
}