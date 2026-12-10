namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Models;

public record OutsideTemperatureResponseDto(
    string DeviceId,
    string Type,
    string Location,
    double Value,
    string Unit,
    string Timestamp
);
