using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class SpecialNeedsData
	{
		[JsonPropertyName("SzakertoiBizottsagJavaslata")]
		public string? comitySuggestion { get; set; }
		[JsonPropertyName("Szakvelemeny")]
		public string? expertOpinion { get; set; }
		[JsonPropertyName("SzakvelemenySzama")]
		public string? expertOpinionNumber { get; set; }
		[JsonPropertyName("KiallitasanakKelte")]
		public string? issueDate { get; set; }
		[JsonPropertyName("KiallitoSzakertoiBizottsagCime")]
		public string? issuingComityAddress { get; set; }
		[JsonPropertyName("KiallitoSzakertoiBizottsagNeve")]
		public string? issuingComityName { get; set; }
		[JsonPropertyName("KovetkezoKotelezoFelulvizsgalatIdopontja")]
		public string? nextReviewDate { get; set; }
		[JsonPropertyName("FelulvizsgalatIdopontjaTanev")]
		public string? nextReviewSemester { get; set; }
		[JsonPropertyName("FogyatekossagNehanyTipusa")]
		public string? specialNeedsType { get; set; }
		[JsonPropertyName("LetszamSuly")]
		public string? weight { get; set; }
	}
}
