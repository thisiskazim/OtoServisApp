using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Auth.Login
{
    public sealed class LoginRequest
    {
        public required string Email { get; init; }
        public required string Password { get; init; }
    }
}
