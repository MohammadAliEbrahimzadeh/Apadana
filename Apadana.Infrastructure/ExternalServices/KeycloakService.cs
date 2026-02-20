using Keycloak.Net;
using Keycloak.Net.Models.Root;
using Keycloak.Net.Models.Users;
using Microsoft.Extensions.Configuration;

public class KeycloakService
{
    private readonly KeycloakClient _client;
    private readonly string _realm;

    public KeycloakService(KeycloakClient client, IConfiguration config)
    {
        _client = client;
        _realm = config["Keycloak:Realm"] ?? "Apadana";
    }

    public async Task<bool> CreateUserAsync(string username, string password, string email, bool temporaryPassword = false)
    {
        var user = new User
        {
            UserName = username,
            Enabled = true,
            Email = email,
            Totp = false,
            EmailVerified = false,  // set true later if you verify email
            Credentials = new List<Credentials>
            {
                new Credentials
                {
                    Type  = "password",
                    Value     = password,
                    Temporary = temporaryPassword
                }
            }
        };

        return await _client.CreateUserAsync(_realm, user);
    }
}