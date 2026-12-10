namespace ClimateMonitoring.Api.Modules.InsideTemperature.Models;
public record InsideTemperatureRequest
(
	string deviceId,
	string type,
	string location,
	string value,
	string unit,
	DateTime timestamp
);