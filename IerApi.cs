namespace TTMC.Kréta
{
	public class IerApi
	{
		private HttpClient client;
		public IerApi(string accessToken, string baseAddress = "https://ier.e-kreta.hu")
		{
			client = new()
			{
				BaseAddress = new(baseAddress)
			};
			client.DefaultRequestHeaders.Add("X-Uzenet-Lokalizacio", "hu-HU");
			client.DefaultRequestHeaders.Authorization = new("Bearer", accessToken);
		}
		public bool getIerEnabled()
		{
			HttpResponseMessage resp = client.GetAsync("/FelhasznaloStatusz/IsEnabledInKretaSzuloiMobilApp").Result;
			string boolean = resp.Content.ReadAsStringAsync().Result;
			return bool.Parse(boolean);
		}
	}
}