using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class QuestionAnswerPost
	{
		[JsonPropertyName("Valasz")]
		public string? answer { get; set; }
		[JsonPropertyName("KerdesId")]
		public int questionId { get; set; }
	}
}
