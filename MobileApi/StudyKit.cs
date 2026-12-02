using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class StudyKit
	{
		[JsonPropertyName("OsztasVege")]
		public string? distributionEnd { get; set; }
		[JsonPropertyName("OsztasKezdete")]
		public string? distributionStart { get; set; }
		[JsonPropertyName("Atvetel")]
		public string? handover { get; set; }
		[JsonPropertyName("IsIgenyelt")]
		public bool isRequested { get; set; }
		[JsonPropertyName("RgykList")]
		public List<RegularChildProtectionBenefit>? regularChildProtectionBenefitList { get; set; }
	}
}
