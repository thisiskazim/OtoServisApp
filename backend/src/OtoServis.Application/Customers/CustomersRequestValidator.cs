using System.ComponentModel.DataAnnotations;
using OtoServis.Domain.Entities;

namespace OtoServis.Application.Customers;

public static class CustomersRequestValidator
{
    public static Dictionary<string, string[]> Validate(CustomerRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.FullName))
            errors["fullName"] = ["Ad soyad zorunludur."];
        else if (request.FullName.Trim().Length > Customer.FullNameMaxLength)
            errors["fullName"] = [$"Ad en fazla {Customer.FullNameMaxLength} karakter olabilir."];

        if (string.IsNullOrWhiteSpace(request.Phone))
            errors["phone"] = ["Telefon numarası zorunludur."];
        else if (request.Phone.Trim().Length > Customer.PhoneMaxLength)
            errors["phone"] = [$"Telefon numarası en fazla {Customer.PhoneMaxLength} karakter olabilir."];

        if (request.SecondaryPhone?.Trim().Length > Customer.PhoneMaxLength)
            errors["secondaryPhone"] = [$"İkinci telefon numarası en fazla {Customer.PhoneMaxLength} karakter olabilir."];

        if (!Enum.IsDefined(request.CustomerType))
            errors["customerType"] = ["Geçerli bir müşteri türü seçilmelidir."];

        if (!string.IsNullOrWhiteSpace(request.Email) && !new EmailAddressAttribute().IsValid(request.Email.Trim()))
            errors["email"] = ["Geçerli bir e-posta adresi girin."];

        return errors;
    }
}
