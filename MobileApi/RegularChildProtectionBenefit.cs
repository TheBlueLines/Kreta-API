using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class RegularChildProtectionBenefit
	{
		[JsonPropertyName("Id")]
		public int id { get; set; }
		[JsonPropertyName("Szam")]
		public string? number { get; set; }
		[JsonPropertyName("ErvVege")]
		public string? validityEnd { get; set; }
		[JsonPropertyName("ErvKezdete")]
		public string? validityStart { get; set; }
	}
}
