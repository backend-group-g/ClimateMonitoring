
using System.ComponentModel.DataAnnotations;

namespace ClimateMonitoring.Api.Modules.InsideHumidity.Models;

public class InsideHumidityRequest
{
    [Required]
    public string? DeviceId { get; set; }

    [Required]
    [RegularExpression("^humidity$")]
    public string? Type { get; set; }

    [Required]
    [RegularExpression("^inside$")]
    public string? Location { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "100")]
    public decimal? Value { get; set; }

    [Required]
    [RegularExpression("^%$")]
    public string? Unit { get; set; }

    [Required]
    public string? Timestamp { get; set; }
}

