using OtoServis.Domain.Enums;

namespace OtoServis.Domain.Entities;

public sealed class Customer:TenantBaseEntity
{
    public const int FullNameMaxLength = 200;
    public const int PhoneMaxLength = 30;
    public CustomerType CustomerType { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string? SecondaryPhone { get; private set; }
    public string? Email { get; private set; }
    public string? Address { get; private set; }
    public string? TaxOffice { get; private set; }
    public string? TaxNumber { get; private set; }
    public string? Notes { get; private set; }



    private Customer()
    {
    }

    public Customer(
        Guid tenantId,
        CustomerType customerType,
        string fullName,
        string phone,
        string? secondaryPhone = null,
        string? email = null,
        string? address = null,
        string? taxOffice = null,
        string? taxNumber = null,
        string? notes = null)
        : base(tenantId)
    {
        SetInformation(
            customerType,
            fullName,
            phone,
            secondaryPhone,
            email,
            address,
            taxOffice,
            taxNumber,
            notes);

    }


    public void UpdateInformation(
        CustomerType customerType,
        string fullName,
        string phone,
        string? secondaryPhone,
        string? email,
        string? address,
        string? taxOffice,
        string? taxNumber,
        string? notes)
    {
        SetInformation(
            customerType,
            fullName,
            phone,
            secondaryPhone,
            email,
            address,
            taxOffice,
            taxNumber,
            notes);

        MarkUpdated();
    }

    private void SetInformation(
        CustomerType customerType,
        string fullName,
        string phone,
        string? secondaryPhone,
        string? email,
        string? address,
        string? taxOffice,
        string? taxNumber,
        string? notes)
    {
        if (!Enum.IsDefined(customerType))
        {
            throw new ArgumentOutOfRangeException(
                nameof(customerType),
                "Geçerli bir müşteri türü seçilmelidir.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        var trimmedName = fullName.Trim();
        var trimmedPhone = phone.Trim();
        var trimmedSecondaryPhone = NormalizeOptional(secondaryPhone);

        if (trimmedName.Length > FullNameMaxLength)
        {
            throw new ArgumentException(
                "Müşteri adı en fazla 200 karakter olabilir.",
                nameof(fullName));
        }

        if (trimmedPhone.Length > PhoneMaxLength)
        {
            throw new ArgumentException(
                "Telefon numarası en fazla 30 karakter olabilir.",
                nameof(phone));
        }

        if (trimmedSecondaryPhone is { Length: > PhoneMaxLength })
        {
            throw new ArgumentException(
                "İkinci telefon numarası en fazla 30 karakter olabilir.",
                nameof(secondaryPhone));
        }

        CustomerType = customerType;
        FullName = trimmedName;
        Phone = trimmedPhone;
        SecondaryPhone = trimmedSecondaryPhone;
        Email = NormalizeOptional(email);
        Address = NormalizeOptional(address);
        TaxOffice = NormalizeOptional(taxOffice);
        TaxNumber = NormalizeOptional(taxNumber);
        Notes = NormalizeOptional(notes);
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
