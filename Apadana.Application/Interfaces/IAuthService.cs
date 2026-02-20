using Radenoor.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Apadana.Application.Interfaces;

public interface IAuthService
{
    Task<CustomResponse> CreateUser(string username, string password, CancellationToken cancellationToken);
}
