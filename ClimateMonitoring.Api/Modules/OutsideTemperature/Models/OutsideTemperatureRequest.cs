using System.ComponentModel.DataAnnotations;

namespace ClimateMonitoring.Api.Modules.OutsideTemperature.Models;

public class OutsideTemperatureRequest
{
    [Required(ErrorMessage = "DeviceId is required.")]
    [StringLength(64, ErrorMessage = "DeviceId must be at most {1} characters.")]
    public string? DeviceId { get; set; }

    [Required(ErrorMessage = "Type is required.")]
    [RegularExpression("temperature", ErrorMessage = "Type must be temperature.")]
    public string? Type { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    
    public string? Location { get; set; }

    [Required(ErrorMessage = "Value is required.")]
    public decimal? Value { get; set; }

    [Required(ErrorMessage = "Unit is required.")]
    [RegularExpression("°C", ErrorMessage = "Unit must be '°C'.")]
    public string? Unit { get; set; }

    [Required(ErrorMessage = "Timestamp is required.")]
    public DateTimeOffset? Timestamp { get; set; }
}
