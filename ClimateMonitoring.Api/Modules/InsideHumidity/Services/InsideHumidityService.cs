
using ClimateMonitoring.Api.Modules.InsideHumidity.Models;
using ClimateMonitoring.Api.Modules.InsideHumidity.Repositories;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ClimateMonitoring.Api.Modules.InsideHumidity.Services;

public class InsideHumidityService : IInsideHumidityService
{
    private readonly IInsideHumidityRepository _repository;

    public InsideHumidityService(IInsideHumidityRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<string> AddInsideHumidity(InsideHumidityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DeviceId))
            return new[] { "DeviceId is required." };

        if (request.Value is null || request.Value < 0 || request.Value > 100)
            return new[] { "Humidity must be between 0 and 100%." };

        if (request.Type != "humidity" || request.Location != "inside" || request.Unit != "%")
            return new[] { "Invalid humidity measurement information." };

        if (string.IsNullOrWhiteSpace(request.Timestamp) ||
            !Regex.IsMatch(request.Timestamp, @"(Z|[+-]\d{2}:\d{2})$") ||
            !DateTimeOffset.TryParse(request.Timestamp, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var timestamp))
            return new[] { "Invalid timestamp. Timezone information is required." };

        _repository.Save(new InsideHumidityResponse
        {
            DeviceId = request.DeviceId,
            Value = request.Value.Value,
            Timestamp = timestamp
        });

        return Array.Empty<string>();
    }

    public InsideHumidityResponse? GetLatestInsideHumidity()
        => _repository.GetLatest();
}