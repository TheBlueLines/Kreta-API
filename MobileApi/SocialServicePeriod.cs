using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class SocialServicePeriod
	{
		[JsonPropertyName("Vege")]
		public string? endDate { get; set; }
		[JsonPropertyName("Kezdete")]
		public string? startDate { get; set; }
	}
}
