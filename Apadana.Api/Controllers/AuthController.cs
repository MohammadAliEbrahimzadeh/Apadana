using Apadana.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Radenoor.Utilities;

namespace Apadana.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }


    [HttpGet]
    [Route(nameof(CreateUser))]
    public async Task<CustomResponse> CreateUser([FromQuery] string username, [FromQuery] string password, CancellationToken cancellationToken) =>
        await _authService.CreateUser(username, password, cancellationToken);
}
