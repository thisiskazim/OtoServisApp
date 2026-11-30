namespace OtoServis.Application.Auth;

public interface ICurrentTenant
{
    Guid? TenantId { get; }
}
