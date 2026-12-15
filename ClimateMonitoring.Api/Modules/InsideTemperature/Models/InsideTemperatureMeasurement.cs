namespace ClimateMonitoring.Api.Modules.InsideTemperature.Models;

public record InsideTemperatureMeasurement
(
	Guid MeasurementId,
	string DeviceId,
	string Type,
	string Location,
	decimal Value,
	string Unit,
	DateTimeOffset Timestamp
);