
namespace ClimateMonitoring.Api.Modules.InsideHumidity.Models;

public class InsideHumidityResponse
{
    public string DeviceId { get; set; } = "";
    public string Type { get; set; } = "humidity";
    public string Location { get; set; } = "inside";
    public decimal Value { get; set; }
    public string Unit { get; set; } = "%";
    public DateTimeOffset Timestamp { get; set; }
}
