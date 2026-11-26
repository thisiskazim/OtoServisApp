using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Auth.Login
{
    public sealed class LoginResponse
    {
        public required string AccessToken { get; init; }
        public string TokenType => "Bearer";
        public required int ExpiresIn { get; init; }
    }
}
