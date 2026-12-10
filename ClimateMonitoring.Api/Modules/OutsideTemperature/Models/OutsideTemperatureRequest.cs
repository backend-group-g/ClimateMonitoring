using System.ComponentModel.DataAnnotations;

namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Models;

public class OutsideTemperatureRequest
{
    [Required(ErrorMessage = "DeviceId is required.")]
    public string? DeviceId { get; set; }

    [Required(ErrorMessage = "Type is required.")]
    [RegularExpression("^temperature$",
        ErrorMessage = "Type must be temperature.")]
    public string? Type { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    [RegularExpression("^outside$",
        ErrorMessage = "Location must be outside.")]
    public string? Location { get; set; }

    [Required(ErrorMessage = "Value is required.")]
    public double? Value { get; set; }

    [Required(ErrorMessage = "Unit is required.")]
    [RegularExpression("^°C$",
        ErrorMessage = "Unit must be °C.")]
    public string? Unit { get; set; }

    [Required(ErrorMessage = "Timestamp is required.")]
    public string? Timestamp { get; set; }
}
