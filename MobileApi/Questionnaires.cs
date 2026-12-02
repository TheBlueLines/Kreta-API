using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class Questionnaires
	{
		[JsonPropertyName("Kerdoivek")]
		public List<TeacherQuestionnaire>? questionnaires { get; set; }
		[JsonPropertyName("BekuldesVege")]
		public string? submissionEnd { get; set; }
		[JsonPropertyName("BekuldesKezdete")]
		public string? submissionStart { get; set; }
	}
}
