using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OtoServis.Application.Auth.Register
{
    public static class RegisterTenantRequestValidator
    {
            public static Dictionary<string, string[]> Validate(RegisterTenantRequest request)
            {
                var errors = new Dictionary<string, string[]>();

                if (string.IsNullOrWhiteSpace(request.CompanyName))
                    errors["companyName"] = ["İşletme adı zorunludur."];

                if (string.IsNullOrWhiteSpace(request.Subdomain))
                    errors["subdomain"] = ["Alt alan adı zorunludur."];

                if (string.IsNullOrWhiteSpace(request.Phone))
                    errors["phone"] = ["Telefon numarası zorunludur."];

                if (string.IsNullOrWhiteSpace(request.FullName))
                    errors["fullName"] = ["Ad soyad zorunludur."];

                if (string.IsNullOrWhiteSpace(request.Email))
                    errors["email"] = ["E-posta adresi zorunludur."];
                else if (!new EmailAddressAttribute().IsValid(request.Email.Trim()))
                    errors["email"] = ["Geçerli bir e-posta adresi girin."];

                if (string.IsNullOrWhiteSpace(request.Password))
                    errors["password"] = ["Parola zorunludur."];

                return errors;
            }
    }
}
