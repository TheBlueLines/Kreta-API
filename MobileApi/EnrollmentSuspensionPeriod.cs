using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class EnrollmentSuspensionPeriod
	{
		[JsonPropertyName("Vege")]
		public string? endDate { get; set; }
		[JsonPropertyName("Id")]
		public string? id { get; set; }
		[JsonPropertyName("Kezdete")]
		public string? startDate { get; set; }
	}
}
