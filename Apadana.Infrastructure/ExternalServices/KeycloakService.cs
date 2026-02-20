using Keycloak.Net;
using Keycloak.Net.Models.Users;
using System.Net.Http;
using System.Text.Json;

public class KeycloakService
{
    private readonly string _keycloakUrl;
    private readonly string _realm;
    private readonly string _clientId;
    private readonly string _clientSecret;

    private KeycloakClient _client;

    public KeycloakService(string keycloakUrl, string realm, string clientId, string clientSecret)
    {
        _keycloakUrl = keycloakUrl;
        _realm = realm;
        _clientId = clientId;
        _clientSecret = clientSecret;
    }

    /// <summary>
    /// Gets a fresh admin token using client credentials
    /// </summary>
    private async Task<string> GetTokenAsync()
    {
        using var http = new HttpClient();

        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _clientId,
            ["client_secret"] = _clientSecret
        };

        var response = await http.PostAsync($"{_keycloakUrl}/realms/{_realm}/protocol/openid-connect/token", new FormUrlEncodedContent(form));
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        return doc.RootElement.GetProperty("access_token").GetString();
    }

    /// <summary>
    /// Create user in Keycloak
    /// </summary>
    public async Task<bool> CreateUserAsync(string username, string password, string email, bool temporaryPassword = false)
    {
        var token = await GetTokenAsync();

        var client = new KeycloakClient(_keycloakUrl, token);

        // Optional: refresh token if needed here
        var user = new User
        {
            UserName = username,
            Enabled = true,
            Email = email,
            Totp = false,
            EmailVerified = false,
            Credentials = new List<Credentials>
            {
                new Credentials { Type = "password", Value = password, Temporary = temporaryPassword }
            }
        };

        return await _client.CreateUserAsync(_realm, user);
    }
}