namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Models;

public record OutsideTemperatureResponse(
    string DeviceId,
    string Type,
    string Location,
    double Value,
    string Unit,
    string Timestamp
);
