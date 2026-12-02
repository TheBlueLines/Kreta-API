using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class TeacherQuestionnaire
	{
		[JsonPropertyName("Kerdoiv")]
		public QuestionnaireTemplate? questionnaire { get; set; }
		[JsonPropertyName("TanitottTantargyak")]
		public string? taughtSubjects { get; set; }
		[JsonPropertyName("TanarId")]
		public int teacherId { get; set; }
		[JsonPropertyName("TanarNev")]
		public string? teacherName { get; set; }
	}
}
