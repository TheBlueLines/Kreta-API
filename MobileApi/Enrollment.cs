using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class Enrollment
	{
		[JsonPropertyName("OsztalyfonokNev")]
		public string? classMasterName { get; set; }
		[JsonPropertyName("OsztalyNev")]
		public string? className { get; set; }
		[JsonPropertyName("Szunetelesek")]
		public List<EnrollmentSuspensionPeriod>? enrollmentSuspensionPeriods { get; set; }
		[JsonPropertyName("VarhatoBefejezese")]
		public string? expectedEndDate { get; set; }
		[JsonPropertyName("FeladatEllatasiHelyId")]
		public string? locationId { get; set; }
		[JsonPropertyName("KoznevelesiAlapfeladat")]
		public string? publicEducationTask { get; set; }
		[JsonPropertyName("Kezdete")]
		public string? startDate { get; set; }
	}
}
