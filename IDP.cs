using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace TTMC.Kréta
{
	public class IDP
	{
		public const string StudentClientId = "kreta-ellenorzo-student-mobile-android";
		public const string StudentRedirectUri = "https://mobil.e-kreta.hu/ellenorzo-student/prod/oauthredirect";
		public const string MobileClientId = "kreta-ellenorzo-mobile-android";
		public const string MobileRedirectUri = "https://mobil.e-kreta.hu/ellenorzo/prod/oauthredirect";
		private const string DefaultScope = "openid email offline_access kreta-ellenorzo-webapi.public kreta-eugyintezes-webapi.public kreta-fileservice-webapi.public kreta-mobile-global-webapi.public kreta-dkt-webapi.public kreta-ier-webapi.public";
		private HttpClient client;
		private string clientId;
		private string redirectUri;
		private string scope;
		public IDP(string baseAddress = "https://idp.e-kreta.hu", string clientId = StudentClientId, string redirectUri = StudentRedirectUri, string scope = DefaultScope)
		{
			client = new(new HttpClientHandler
			{
				AllowAutoRedirect = false,
				CookieContainer = new()
			})
			{
				BaseAddress = new(baseAddress)
			};
			this.clientId = clientId;
			this.redirectUri = redirectUri;
			this.scope = scope;
		}
		public Authentication Login(string instituteCode, string username, string password, string? twoFactorCode = null)
		{
			string verifier = RandomString(64);
			string challenge = Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
			string state = RandomString(16);
			string nonce = RandomString(16);
			Dictionary<string, string> parameters = new()
			{
				["client_id"] = clientId,
				["redirect_uri"] = redirectUri,
				["response_type"] = "code",
				["scope"] = scope,
				["code_challenge"] = challenge,
				["code_challenge_method"] = "S256",
				["state"] = state,
				["nonce"] = nonce
			};
			string query = string.Join("&", parameters.Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value)}"));
			HttpResponseMessage authorize = client.GetAsync($"/connect/authorize?{query}").Result;
			string loginUrl = GetLocation(authorize) ?? throw new Exception($"The authorization request did not redirect ({authorize.StatusCode}).");
			if (loginUrl.Contains("/home/error", StringComparison.OrdinalIgnoreCase))
			{
				throw new Exception($"The authorization request was rejected by the server: {loginUrl}");
			}
			string loginPage = client.GetStringAsync(Absolute(loginUrl)).Result;
			HttpResponseMessage login = client.PostAsync("/account/login", new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["ReturnUrl"] = WebUtility.HtmlDecode(HiddenValue(loginPage, "ReturnUrl")),
				["ClientId"] = string.Empty,
				["IsTemporaryLogin"] = "False",
				["UserName"] = username,
				["Password"] = password,
				["InstituteCode"] = instituteCode,
				["loginType"] = "InstituteLogin",
				["__RequestVerificationToken"] = HiddenValue(loginPage, "__RequestVerificationToken")
			})).Result;
			string? location = GetLocation(login);
			string callbackUrl;
			if (location == null)
			{
				throw new Exception(ValidationMessage(login, "Login failed."));
			}
			if (location.Contains("/account/loginwithtwofactor", StringComparison.OrdinalIgnoreCase))
			{
				if (string.IsNullOrEmpty(twoFactorCode))
				{
					throw new Exception("Two-factor authentication is enabled for this account, a six digit code is required.");
				}
				callbackUrl = TwoFactor(Absolute(location), twoFactorCode);
			}
			else
			{
				callbackUrl = WebUtility.HtmlDecode(location);
			}
			HttpResponseMessage callback = client.GetAsync(Absolute(callbackUrl)).Result;
			string redirect = GetLocation(callback) ?? throw new Exception($"The authorization callback did not redirect ({callback.StatusCode}).");
			string? code = QueryValue(redirect, "code");
			if (string.IsNullOrEmpty(code))
			{
				throw new Exception($"The authorization callback does not contain a code: {redirect}");
			}
			if (!string.Equals(QueryValue(redirect, "state"), state, StringComparison.Ordinal))
			{
				throw new Exception("The state returned by the server does not match the request.");
			}
			HttpResponseMessage token = client.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["grant_type"] = "authorization_code",
				["code"] = code,
				["redirect_uri"] = redirectUri,
				["client_id"] = clientId,
				["code_verifier"] = verifier
			})).Result;
			return Deserialize<Authentication>(token.Content.ReadAsStringAsync().Result);
		}
		public Authentication RefreshToken(string instituteCode, string refreshToken)
		{
			HttpResponseMessage token = client.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["grant_type"] = "refresh_token",
				["refresh_token"] = refreshToken,
				["client_id"] = clientId
			})).Result;
			return Deserialize<Authentication>(token.Content.ReadAsStringAsync().Result);
		}
		private string TwoFactor(string url, string twoFactorCode)
		{
			if (twoFactorCode.Length != 6 || !twoFactorCode.All(char.IsAsciiDigit))
			{
				throw new Exception("The two-factor code must be six digits.");
			}
			string page = client.GetStringAsync(url).Result;
			List<KeyValuePair<string, string>> form = new()
			{
				new("ReturnUrl", WebUtility.HtmlDecode(HiddenValue(page, "ReturnUrl"))),
				new("ClientId", HiddenValue(page, "ClientId")),
				new("RememberLogin", "False"),
				new("VerificationType", "Totp"),
				new("PredefinedVerificationValue", string.Empty)
			};
			foreach (char digit in twoFactorCode)
			{
				form.Add(new("VerificationValue", digit.ToString()));
			}
			form.Add(new("__RequestVerificationToken", HiddenValue(page, "__RequestVerificationToken")));
			HttpResponseMessage response = client.PostAsync("/account/loginwithtwofactor", new FormUrlEncodedContent(form)).Result;
			string? location = GetLocation(response);
			if (location != null)
			{
				if (location.Contains("/connect/authorize/callback", StringComparison.OrdinalIgnoreCase))
				{
					return WebUtility.HtmlDecode(location);
				}
				throw new Exception($"Two-factor authentication failed: {location}");
			}
			string html = response.Content.ReadAsStringAsync().Result;
			string? error = ValidationError(html);
			if (error != null)
			{
				throw new Exception(error);
			}
			Match match = Regex.Match(html, "href=\"([^\"]*connect/authorize/callback[^\"]*)\"", RegexOptions.IgnoreCase);
			if (!match.Success)
			{
				throw new Exception($"Two-factor authentication failed ({(int)response.StatusCode}).");
			}
			return WebUtility.HtmlDecode(match.Groups[1].Value);
		}
		private string Absolute(string url)
		{
			return new Uri(client.BaseAddress!, url).ToString();
		}
		private string? GetLocation(HttpResponseMessage response)
		{
			return response.Headers.Location?.ToString();
		}
		private static string RandomString(int byteCount)
		{
			return Base64Url(RandomNumberGenerator.GetBytes(byteCount));
		}
		private static string Base64Url(byte[] data)
		{
			return Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');
		}
		private static string? QueryValue(string url, string key)
		{
			int start = url.IndexOf('?');
			if (start < 0)
			{
				return null;
			}
			foreach (string pair in url.Substring(start + 1).Split('&'))
			{
				int separator = pair.IndexOf('=');
				if (separator > 0 && pair.Substring(0, separator) == key)
				{
					return Uri.UnescapeDataString(pair.Substring(separator + 1));
				}
			}
			return null;
		}
		private static string HiddenValue(string html, string name)
		{
			Match input = Regex.Match(html, $"<input[^>]*name=\"{Regex.Escape(name)}\"[^>]*>", RegexOptions.IgnoreCase);
			if (!input.Success)
			{
				throw new Exception($"The '{name}' field is missing from the IDP page.");
			}
			Match value = Regex.Match(input.Value, "value=\"([^\"]*)\"", RegexOptions.IgnoreCase);
			return value.Success ? value.Groups[1].Value : string.Empty;
		}
		private static string ValidationMessage(HttpResponseMessage response, string fallback)
		{
			return ValidationError(response.Content.ReadAsStringAsync().Result) ?? fallback;
		}
		private static string ValidationMessage(string html, string fallback)
		{
			return ValidationError(html) ?? fallback;
		}
		private static string? ValidationError(string html)
		{
			foreach (Match match in Regex.Matches(html, "class=\"validation[^\"]*\"[^>]*>(.*?)</div>", RegexOptions.Singleline | RegexOptions.IgnoreCase))
			{
				string text = Regex.Replace(match.Groups[1].Value, "<[^>]+>", " ");
				text = Regex.Replace(WebUtility.HtmlDecode(text), @"\s+", " ").Trim();
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			return null;
		}
		private T Deserialize<T>(string text)
		{
			if (text.StartsWith('{') && text.EndsWith('}'))
			{
				MobileException? exception = JsonSerializer.Deserialize<MobileException>(text);
				if (exception != null && !string.IsNullOrEmpty(exception.Message))
				{
					throw new Exception(exception.Message);
				}
				Error? error = JsonSerializer.Deserialize<Error>(text);
				if (error != null && !string.IsNullOrEmpty(error.error))
				{
					throw new Exception(string.IsNullOrEmpty(error.error_description) ? error.error : $"{error.error} ({error.error_description})");
				}
			}
			T? nzx = JsonSerializer.Deserialize<T>(text);
			if (nzx != null)
			{
				return nzx;
			}
			throw new Exception(text);
		}
	}
	public class Error
	{
		public string? error { get; set; }
		public string? error_description { get; set; }
	}
}
