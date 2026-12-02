using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class NepEvent
	{
		[JsonPropertyName("Helyszin")]
		public string? address { get; set; }
		[JsonPropertyName("Datum")]
		public string? creationDateAsString { get; set; }
		[JsonPropertyName("Vege")]
		public string? eventEndTimeAsString { get; set; }
		[JsonPropertyName("Kezdete")]
		public string? eventStartTimeAsString { get; set; }
		[JsonPropertyName("ProgramNev")]
		public string? eventTitle { get; set; }
		[JsonPropertyName("GondviseloElfogadas")]
		public bool? hasGuardianPermission { get; set; }
		[JsonPropertyName("Megjelent")]
		public bool hasStudentAppeared { get; set; }
		[JsonPropertyName("SzervezetNev")]
		public string? organizationName { get; set; }
		[JsonPropertyName("Id")]
		public int uid { get; set; }
	}
}
