using ClimateMonitoring.Api.Modules.OutsideTemperature.Models;
using ClimateMonitoring.Api.Modules.OutsideTemperature.Repositories;
using System.ComponentModel.DataAnnotations;

namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Services;

public class OutsideTemperatureService : IOutsideTemperatureService
{
    private readonly IOutsideTemperatureRepository _repository;

    public OutsideTemperatureService(IOutsideTemperatureRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<string> AddOutsideTemperature(OutsideTemperatureRequest outsideTemperatureRequest)
    {
        var measurementOutsideTemperatureDto = new OutsideTemperatureResponseDto(
            outsideTemperatureRequest.DeviceId!,
            outsideTemperatureRequest.Type!,
            outsideTemperatureRequest.Location!,
            outsideTemperatureRequest.Value!.Value,
            outsideTemperatureRequest.Unit!,
            outsideTemperatureRequest.Timestamp!);

        _repository.AddOutsideTemperature(measurementOutsideTemperatureDto);

        return Array.Empty<string>();
    }

    public OutsideTemperatureResponseDto? GetLatestOutsideTemperature()
    {
        return _repository.GetLatestOutsideTemperature();
    }
}
