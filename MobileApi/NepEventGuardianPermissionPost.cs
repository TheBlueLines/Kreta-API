using System.Text.Json.Serialization;

namespace TTMC.Kréta
{
	public class NepEventGuardianPermissionPost
	{
		[JsonPropertyName("Id")]
		public int eventId { get; set; }
		[JsonPropertyName("Dontes")]
		public bool? isPermitted { get; set; }
	}
}
