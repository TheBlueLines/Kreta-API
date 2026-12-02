using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class DriversLicenseRegistrationStatus
	{
		[JsonPropertyName("gondviseloJovahagytaDatum")]
		public string? approvalDate { get; set; }
		[JsonPropertyName("gondviseloNev")]
		public string? approvedBy { get; set; }
		[JsonPropertyName("id")]
		public long id { get; set; }
		[JsonPropertyName("gondviseloJovahagyta")]
		public bool isApprovedByGuardian { get; set; }
		[JsonPropertyName("anyjaNeveUtoNev")]
		public string? mothersGivenName { get; set; }
		[JsonPropertyName("anyjaNeveElotag")]
		public string? mothersNamePrefix { get; set; }
		[JsonPropertyName("anyjaNeveVezetekNev")]
		public string? mothersSurname { get; set; }
		[JsonPropertyName("szuletesiUtoNev")]
		public string? studentBirthGivenName { get; set; }
		[JsonPropertyName("szuletesiNevElotag")]
		public string? studentBirthNamePrefix { get; set; }
		[JsonPropertyName("szuletesiVezetekNev")]
		public string? studentBirthSurname { get; set; }
		[JsonPropertyName("szuletesiDatum")]
		public string? studentDateOfBirth { get; set; }
		[JsonPropertyName("utoNev")]
		public string? studentGivenName { get; set; }
		[JsonPropertyName("nevElotag")]
		public string? studentNamePrefix { get; set; }
		[JsonPropertyName("szuletesiHely")]
		public string? studentPlaceOfBirth { get; set; }
		[JsonPropertyName("vezetekNev")]
		public string? studentSurname { get; set; }
	}
}
