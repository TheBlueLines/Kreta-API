using System.Security.Cryptography;
using System.Text;

namespace TTMC.Kréta
{
	public class AuthorizationPolicy
	{
		private HMACSHA512 hmac;
		public readonly string version = "v3";
		public AuthorizationPolicy(string secret = "5Kmpmgd5fJ")
		{
			hmac = new()
			{
				Key = Encoding.ASCII.GetBytes(secret)
			};
		}
		public string Encode(string text)
		{
			return Convert.ToBase64String(hmac.ComputeHash(Encoding.ASCII.GetBytes(text)));
		}
	}
}