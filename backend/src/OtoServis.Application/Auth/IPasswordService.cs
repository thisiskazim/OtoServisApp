using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Auth
{
    public interface IPasswordService
    {
        string HashPassword(string password); // kayıt sırasında
        bool VerifyPassword(string password, string passwordHash); //giriş sırasında
    }
}
