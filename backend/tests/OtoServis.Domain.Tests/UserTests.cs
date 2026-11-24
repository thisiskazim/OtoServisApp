using System.Globalization;
using OtoServis.Domain.Entities;

namespace OtoServis.Domain.Tests;

public class UserTests
{
    private const string Phone = "05550000000";
    private const string Hash = "test-hash-from-password-service";

    [Fact]
    public void Create_RejectsMissingTenant()
    {
        Assert.Throws<ArgumentException>("tenantId", () =>
            new User(Guid.Empty, "Ali", "ali@example.com", Phone, Hash));
    }

    [Theory]
    [InlineData(null, "ali@example.com", Phone, Hash, "fullName")]
    [InlineData("", "ali@example.com", Phone, Hash, "fullName")]
    [InlineData("   ", "ali@example.com", Phone, Hash, "fullName")]
    [InlineData("Ali", null, Phone, Hash, "email")]
    [InlineData("Ali", "", Phone, Hash, "email")]
    [InlineData("Ali", "   ", Phone, Hash, "email")]
    [InlineData("Ali", "ali@example.com", null, Hash, "phone")]
    [InlineData("Ali", "ali@example.com", "", Hash, "phone")]
    [InlineData("Ali", "ali@example.com", "   ", Hash, "phone")]
    [InlineData("Ali", "ali@example.com", Phone, null, "passwordHash")]
    [InlineData("Ali", "ali@example.com", Phone, "", "passwordHash")]
    [InlineData("Ali", "ali@example.com", Phone, "   ", "passwordHash")]
    public void Create_RejectsMissingRequiredField(
        string? fullName, string? email, string? phone, string? passwordHash, string expectedParameter)
    {
        var error = Assert.ThrowsAny<ArgumentException>(() =>
            new User(Guid.NewGuid(), fullName!, email!, phone!, passwordHash!));

        Assert.Equal(expectedParameter, error.ParamName);
    }

    [Fact]
    public void Create_NormalizesEmailIndependentlyOfCultureAndTenant()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            var first = new User(Guid.NewGuid(), "  Ali  ", "  ali@example.com  ", $" {Phone} ", Hash);

            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            var second = new User(Guid.NewGuid(), "Ali", "ALI@EXAMPLE.COM", Phone, Hash);

            Assert.Equal("ALI@EXAMPLE.COM", first.NormalizedEmail);
            Assert.Equal(first.NormalizedEmail, second.NormalizedEmail);
            Assert.Equal("ali@example.com", first.Email);
            Assert.Equal("Ali", first.FullName);
            Assert.Equal(Phone, first.Phone);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void DeactivateAndReactivate_PreserveTenantAndCredentials()
    {
        var tenantId = Guid.NewGuid();
        var user = new User(tenantId, "Servis Yetkilisi", "user@example.com", Phone, Hash);
        var id = user.Id;

        Assert.True(user.IsActive);
        user.Deactivate();
        Assert.False(user.IsActive);
        user.Activate();

        Assert.True(user.IsActive);
        Assert.Equal(id, user.Id);
        Assert.Equal(tenantId, user.TenantId);
        Assert.Equal(Hash, user.PasswordHash);
    }
}
