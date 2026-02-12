using Aspire.Hosting.Docker.Resources.ServiceNodes;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddDockerComposeEnvironment("docker");



var DbServer = builder.AddParameter("DbServer", "mongodb://root:alialialiali123@45.129.36.46:27017/?directConnection=true");
var DBName = builder.AddParameter("DBName", "Kojamouz");
var XSeanAuthUrl = builder.AddParameter("XSeanAuthUrl", "http://localhost:5183/");
var XSeanAuthToken = builder.AddParameter("XSeanAuthToken", "01983101-91ae-74bf-b124-865804c0c27c");
var XSeanAuthSecret = builder.AddParameter("XSeanAuthSecret", "Key");
var XSeanAuthApiKey = builder.AddParameter("XSeanAuthApiKey", "rP1h9GyJdPyrurxKdK0nPjn1plHNrF4wCjYNq0tpZ4jxeIe2yOt33RVs4bHUiYkPQYvdC4XzEr0Umr0lZq80ZkRBg7UBWuerMVHp6JOEhZq8puxpDeuNMtxME8U1lW3HbuSzpJDsTzhd6OXYPeZcS0UMmll7VHo8odooM0CSfWsEXoktwSdQTLZJt3k4QhKwSwFYwHam6T6mmW6joMvsgZfEaRY9XG9OUvdET9ZEWuvOIZ79Y0QLrlFd18d3qj41");

Volume ApiVolume = new() { Name = "api-volume-data", Source = "./ApiFiles", Type = "bind", Target = "/app/files", ReadOnly = false };
Volume ApiVolume2 = new() { Name = "api-volume-secret", Source = "./ApiSecrets", Type = "bind", Target = "/app/secrets", ReadOnly = false };

builder.AddProject<Projects.Kojamouz_Web>("kojamouz-web",p => p.ExcludeLaunchProfile = true)
    .WithEnvironment("ConnectionStrings__MongoDB", DbServer)
    .WithEnvironment("DBName", DBName)
    .WithEnvironment("XSean_Auth:Url", XSeanAuthUrl)
    .WithEnvironment("XSean_Auth:Token", XSeanAuthToken)
    .WithEnvironment("XSean_Auth:Secret", XSeanAuthSecret)
    .WithEnvironment("XSean_Auth:ApiKey", XSeanAuthApiKey)
    .WithHttpEndpoint(5001, 5001, isProxied: false)
    .PublishAsDockerComposeService((r, s) =>
    {
        s.ReadOnly = false;
        s.Restart = "always";
        s.User = "root";
        s.Ports = ["5001:5001"];
        s.AddVolume(ApiVolume);
        s.AddVolume(ApiVolume2);
    });

builder.Build().Run();