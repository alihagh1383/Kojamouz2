using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Security.Cryptography;

namespace Kojamouz.UseCase._Base
{
    public class XSeanAuthConfig
    {
        public string Url { get; set; } = null!;
        public string Token { get; set; } = null!;
        public string Secret { get; set; } = null!;
        public RsaSecurityKey RsaSecret
        {
            get
            {
                RSA v = RSA.Create();
                v.ImportFromPem(File.ReadAllText(Secret));
                return new(v);
            }
        }
        public string ApiKey { get; set; } = null!;
        private async Task<string> GetResult(string url, CancellationToken cancellationToken)
        {
            Console.WriteLine(url);
            HttpClient client = new()
            {
                BaseAddress = new Uri(Url)
            };
            HttpResponseMessage r = await client.GetAsync(url, cancellationToken);
            string c = await r.Content.ReadAsStringAsync(cancellationToken);
            return c;
        }

        private static JToken GetValue(string result)
        {
            Console.WriteLine(result);
            JObject j = JObject.Parse(result);
            if (j["isSuccess"]?.ToString().ToLower() != "true")
                throw new Exception(j["error"]?.ToString());
            string v = j["value"]?.ToString() ?? "";
            return v;
        }
        public async Task<bool> RegisterUserByPhone(string phone, string username, CancellationToken cancellationToken)
        {
            string c = await GetResult(
                $"/site/v1/user/register/byPhone?phone={Uri.EscapeDataString(phone)}&username={Uri.EscapeDataString(username)}&apiKey={ApiKey}",
                cancellationToken);
            GetValue(c);
            return true;
        }
        public async Task<string> LoginUserByPhone(string phone, string otp, CancellationToken cancellationToken)
        {
            string c = await GetResult(
                $"/site/v1/user/login/byPhone?phone={Uri.EscapeDataString(phone)}&otp={Uri.EscapeDataString(otp)}&apiKey={ApiKey}",
                cancellationToken);
            return GetValue(c).ToString();
        }
        public async Task<string> GetOtpForPhone(string phone, CancellationToken cancellationToken)
        {
            string c = await GetResult(
                $"/site/v1/user/otp/forPhone?phone={Uri.EscapeDataString(phone)}&&apiKey={ApiKey}",
                cancellationToken);
            return GetValue(c).ToString();
        }
        public record Profile(string Username, string Email, string Phone, bool? EmailVerified, bool? PhoneVerified, string[] Roles);
        public async Task<Profile> GetProfile(string accessToken, CancellationToken cancellationToken)
        {
            string c = await GetResult(
                $"/site/v1/user/getProfile?userId={accessToken}&apiKey={ApiKey}",
                cancellationToken);
            return JsonConvert.DeserializeObject<Profile>(GetValue(c).ToString())!;
        }
    }
}
