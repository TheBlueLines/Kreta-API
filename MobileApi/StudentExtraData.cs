using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class StudentExtraData
	{
		[JsonPropertyName("BTMN")]
		public BehaviourProblems? behaviourProblems { get; set; }
		[JsonPropertyName("OktatasiAzonosito")]
		public string? educationId { get; set; }
		[JsonPropertyName("Jogviszonyok")]
		public List<Enrollment>? enrollments { get; set; }
		[JsonPropertyName("MeresiAzonosito")]
		public string? examId { get; set; }
		[JsonPropertyName("ElozoIntezmeny")]
		public string? previousInstitute { get; set; }
		[JsonPropertyName("BiztosKezdetGyerekhaz")]
		public SocialServicePeriod? socialServicePeriod { get; set; }
		[JsonPropertyName("SNI")]
		public SpecialNeedsData? specialNeedsData { get; set; }
	}
}
