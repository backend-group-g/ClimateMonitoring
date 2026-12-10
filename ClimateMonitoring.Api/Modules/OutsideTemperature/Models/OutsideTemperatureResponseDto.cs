namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Models;

public record OutsideTemperatureResponseDto(
    string DeviceId,
    string Type,
    string Location,
    decimal Value,
    string Unit,
    string Timestamp
);
