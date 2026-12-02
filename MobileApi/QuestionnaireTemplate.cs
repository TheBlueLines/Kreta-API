using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class QuestionnaireTemplate
	{
		[JsonPropertyName("Id")]
		public int id { get; set; }
		[JsonPropertyName("Kerdesek")]
		public List<QuestionTemplate>? questions { get; set; }
		[JsonPropertyName("BekuldesVege")]
		public string? submissionDeadline { get; set; }
	}
}
