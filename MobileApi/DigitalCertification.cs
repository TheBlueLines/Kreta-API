using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class DigitalCertification
	{
		[JsonPropertyName("KiallitasDatum")]
		public string? dateOfIssueString { get; set; }
		[JsonPropertyName("Id")]
		public long id { get; set; }
		[JsonPropertyName("Megnevezes")]
		public string? name { get; set; }
		[JsonPropertyName("TanevNev")]
		public string? schoolYearName { get; set; }
		[JsonPropertyName("TipusNev")]
		public string? typeName { get; set; }
	}
}
