
using System.ComponentModel.DataAnnotations;

namespace ClimateMonitoring.Api.Modules.InsideTemperature.Models;

public class InsideTemperatureRequest : IValidatableObject
{
	[Required(ErrorMessage = "Missing DeviceId")]
	public string DeviceId { get; set; } = string.Empty;

	[Required(ErrorMessage = "Missing Type")]
	public string Type { get; set; } = string.Empty;

	[Required(ErrorMessage = "Missing Location")]
	public string Location { get; set; } = string.Empty;

	[Required(ErrorMessage = "Missing Value")]
	[Range(typeof(decimal), "0", "100", ErrorMessage = "Temperature must be between 0 and 100")]
	public decimal? Value { get; set; }

	[Required(ErrorMessage = "Missing Unit")]
	[RegularExpression(@"^°C$", ErrorMessage = "Unit must be °C")]
	public string Unit { get; set; } = string.Empty;

	[Required(ErrorMessage = "Missing Timestamp")]
	public DateTimeOffset? Timestamp { get; set; }

	public IEnumerable<ValidationResult> Validate(
		ValidationContext validationContext)
	{
		if (Timestamp.HasValue && Timestamp.Value > DateTimeOffset.UtcNow)
		{
			yield return new ValidationResult(
				"Timestamp cannot be in the future",
				new[] { nameof(Timestamp) });
		}
	}
}