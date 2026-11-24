using OtoServis.Domain.Entities;

namespace OtoServis.Domain.Tests;

public class TenantTests
{
    private const string Phone = "05550000000";

    [Theory]
    [InlineData(null, "ornek", Phone, "companyName")]
    [InlineData("", "ornek", Phone, "companyName")]
    [InlineData("   ", "ornek", Phone, "companyName")]
    [InlineData("Örnek Servis", null, Phone, "subdomain")]
    [InlineData("Örnek Servis", "", Phone, "subdomain")]
    [InlineData("Örnek Servis", "   ", Phone, "subdomain")]
    [InlineData("Örnek Servis", "ornek", null, "phone")]
    [InlineData("Örnek Servis", "ornek", "", "phone")]
    [InlineData("Örnek Servis", "ornek", "   ", "phone")]
    public void Create_RejectsMissingRequiredField(
        string? companyName, string? subdomain, string? phone, string expectedParameter)
    {
        var error = Assert.ThrowsAny<ArgumentException>(() => new Tenant(companyName!, subdomain!, phone!));

        Assert.Equal(expectedParameter, error.ParamName);
    }

    [Fact]
    public void Create_NormalizesCompanyContactInformation()
    {
        var tenant = new Tenant("  Örnek Servis  ", " OrNeK ", $" {Phone} ");

        Assert.Equal("Örnek Servis", tenant.CompanyName);
        Assert.Equal("ornek", tenant.Subdomain);
        Assert.Equal(Phone, tenant.Phone);
    }

    [Fact]
    public void HasWriteAccessAt_RequiresActiveTenantAndUnexpiredSubscription()
    {
        var tenant = new Tenant("Örnek Servis", "ornek", Phone);
        var end = tenant.CreatedAt.AddDays(30);
        var beforeEnd = end.AddTicks(-1);

        Assert.Equal(end, tenant.SubscriptionEndDate);
        Assert.True(tenant.HasWriteAccessAt(beforeEnd));
        Assert.False(tenant.HasWriteAccessAt(end));
        tenant.Deactivate();
        Assert.False(tenant.HasWriteAccessAt(beforeEnd));
        tenant.Activate();
        Assert.True(tenant.HasWriteAccessAt(beforeEnd));
        Assert.False(tenant.HasWriteAccessAt(end.AddDays(1)));
    }
}
