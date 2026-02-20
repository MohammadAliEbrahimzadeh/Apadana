using Apadana.Application.Interfaces;
using Radenoor.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Apadana.Application.Services;

public class AuthService : IAuthService
{
    private readonly KeycloakService _keycloakService;

    public AuthService(KeycloakService keycloakService)
    {
        _keycloakService = keycloakService;
    }

    public async Task<CustomResponse> CreateUser(string username, string password, CancellationToken cancellationToken)
    {
        var result = await _keycloakService.CreateUserAsync(username, password, "mohammad772.me@gmail.com");

        return new CustomResponse();
    }
}
