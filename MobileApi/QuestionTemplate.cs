using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class QuestionTemplate
	{
		[JsonPropertyName("Id")]
		public int id { get; set; }
		[JsonPropertyName("Text")]
		public string? text { get; set; }
		[JsonPropertyName("Tipus")]
		public string? type { get; set; }
	}
}
