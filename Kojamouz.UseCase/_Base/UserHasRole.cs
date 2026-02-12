using Kojamouz.Domain.Institute;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace Kojamouz.UseCase._Base
{
    public class UserHasRole(IOptions<XSeanAuthConfig> options)
    {
        private XSeanAuthConfig Config => options.Value;

        public record User(
            string Id,
            string Username,
            string Name,
            string Family,
            string Birthday,
            string Phone,
            string NationalCode,
            string Gender);

        public Task<User> GetUser(Guid userId) =>
           Task.FromResult<User>( new User("Id", "Username", "Name","Family", "Birthday", "Phone", "NationalCode", "Gender"));

        public Task<User> GetUser(string phone, CancellationToken cancellation) => 
            Task.FromResult<User>(new User("Id", "Username", "Name", "Family", "Birthday", "Phone", "NationalCode", "Gender"));

        public async Task<(bool s, JToken? v, string? e)> GetResponse(string Url, HttpMethod? method = null)
        {
            method ??= HttpMethod.Get;
            HttpClient clint = new()
            {
                BaseAddress = new Uri(Config.Url)
            };

            HttpResponseMessage r = await clint.SendAsync(new HttpRequestMessage(method, Url));
            HttpResponseMessage m = r.EnsureSuccessStatusCode();
            string c = await m.Content.ReadAsStringAsync();
            JObject j = JObject.Parse(c);
            return (
                j["isSuccess"]?.Value<bool?>() ?? false,
                j["value"],
                j["errorName"]?.Value<string>());
        }

        public async Task<bool> ValidUser(Guid userId, CancellationToken cancellation)
        {
            return true;
            string url = $"http://auth.kojamouz.ir/Site/v1/user/Profile/apiKey?apiKey={Config.ApiKey}&UserId={userId}";
            (bool s, JToken? v, string? e) r = await GetResponse(url);
            return r.s;
        }

        public async Task<bool> AddLocationRange(Guid userId, CancellationToken cancellation)
        {
            return true;
            string url = $"http://auth.kojamouz.ir/Site/v1/user/Profile/apiKey?apiKey={Config.ApiKey}&UserId={userId}";
            (bool s, JToken? v, string? e) r = await GetResponse(url);
            if (!r.s) return false;
            return r.v?["roles"] is not null && r.v["roles"]!.Any(role => role["value"]!.Value<string>() == "Admin");
        }

        public async Task<bool> AddCategory(Guid userId, CancellationToken cancellation)
        {
            return true;
            string url = $"http://auth.kojamouz.ir/Site/v1/user/Profile/apiKey?apiKey={Config.ApiKey}&UserId={userId}";
            (bool s, JToken? v, string? e) r = await GetResponse(url);
            if (!r.s) return false;
            return r.v?["roles"] is not null && r.v["roles"]!.Any(role => role["value"]!.Value<string>() == "Admin");
        }

        public async Task<bool> VerifyCourseBase(Guid userId, CancellationToken cancellation)
        {
            return true;
            string url = $"http://auth.kojamouz.ir/Site/v1/user/Profile/apiKey?apiKey={Config.ApiKey}&UserId={userId}";
            (bool s, JToken? v, string? e) r = await GetResponse(url);
            if (!r.s) return false;
            return r.v?["roles"] is not null && r.v["roles"]!.Any(role => role["value"]!.Value<string>() == "Admin");
        }

        public async Task<bool> VerifyInstitute(Guid userId, CancellationToken cancellation)
        {
            return true;
            string url = $"http://auth.kojamouz.ir/Site/v1/user/Profile/apiKey?apiKey={Config.ApiKey}&UserId={userId}";
            (bool s, JToken? v, string? e) r = await GetResponse(url);
            if (!r.s) return false;
            return r.v?["roles"] is not null && r.v["roles"]!.Any(role => role["value"]!.Value<string>() == "Admin");
        }
        public bool InstituteOwner(Guid userId, InstituteModel institute) => (institute.Owner == userId);
        public bool AddCourseBase(Guid userId, InstituteModel institute) => (institute.Owner == userId);
        public bool AddCourse(Guid userId, InstituteModel institute) => (institute.Owner == userId);
        public bool GetCourseBase(Guid userId, InstituteModel institute) => (institute.Owner == userId);
        public Task<bool> ExistUser(string phone, CancellationToken cancellation) => Task.FromResult(true);
        public Task<bool> UserIsTeacher(string phone, CancellationToken cancellation) => Task.FromResult(true);
        public Task AddUser(string phone, string password, CancellationToken cancellation)
        {
            return Task.CompletedTask;
        }
        public Task AddTecherRole(string phone, CancellationToken cancellation)
        {
            return Task.CompletedTask;
        }
    }
}