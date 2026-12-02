using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class QuestionnairePost
	{
		[JsonPropertyName("Valaszok")]
		public List<QuestionAnswerPost>? answers { get; set; }
		[JsonPropertyName("TanarId")]
		public int teacherId { get; set; }
	}
}
