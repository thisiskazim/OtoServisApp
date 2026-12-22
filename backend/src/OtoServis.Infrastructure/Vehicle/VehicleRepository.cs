using Microsoft.EntityFrameworkCore;
using Npgsql;
using OtoServis.Application.Common.Pagination;
using OtoServis.Application.Vehicles;
using OtoServis.Domain.Entities;
using OtoServis.Infrastructure.Persistence;

namespace OtoServis.Infrastructure.Vehicles;

public sealed class VehicleRepository(OtoServisDbContext db) : IVehicleRepository
{
    internal const string PlateIndex = "UX_Vehicles_Tenant_Plate";
    internal const string VinIndex = "UX_Vehicles_Tenant_Vin";
    internal const string CustomerForeignKey = "FK_Vehicles_TenantCustomer";

    private static readonly Dictionary<string, VehicleWriteStatus> Conflicts = new()
    {
        [PlateIndex] = VehicleWriteStatus.PlateAlreadyInUse,
        [VinIndex] = VehicleWriteStatus.VinAlreadyInUse,
        ["PK_VehicleQrTags"] = VehicleWriteStatus.QrConflict
    };

    private IQueryable<Vehicle> LocalVehicles(Guid tenantId) =>
        db.Vehicles.Where(v => v.TenantId == tenantId);

    public Task<Vehicle?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct) =>
        LocalVehicles(tenantId).SingleOrDefaultAsync(v => v.Id == id, ct);

    public Task<Vehicle?> GetByVinAsync(Guid tenantId, string normalizedVin, CancellationToken ct) =>
        LocalVehicles(tenantId).AsNoTracking().SingleOrDefaultAsync(v => v.Vin == normalizedVin, ct);

    public async Task<PagedResponse<Vehicle>> ListAsync(Guid tenantId, string? normalizedVin, int page, int pageSize, CancellationToken ct)
    {
        var query = LocalVehicles(tenantId).AsNoTracking();
        if (normalizedVin != null)
            query = query.Where(v => v.Vin == normalizedVin);

        var total = await query.CountAsync(ct);
        var offset = ((long)page - 1) * pageSize;
        if (offset >= total)
            return new([], page, pageSize, total);

        var items = await query.OrderBy(v => v.PlateNumber).ThenBy(v => v.Id)
            .Skip((int)offset).Take(pageSize).ToListAsync(ct);
        return new(items, page, pageSize, total);
    }

    public Task<VehicleWriteStatus> AddAsync(
      Vehicle vehicle,
      VehicleQrTag? qrLink,
      CancellationToken ct)
    {
        db.Vehicles.Add(vehicle);
        return SaveAsync(vehicle, qrLink, ct);
    }

    public Task<VehicleWriteStatus> SaveUpdateAsync(
        Vehicle vehicle,
        VehicleQrTag? qrLink,
        CancellationToken ct)
    {
        return SaveAsync(vehicle, qrLink, ct);
    }

    private async Task<VehicleWriteStatus> SaveAsync(
        Vehicle vehicle,
        VehicleQrTag? qrLink,
        CancellationToken ct)
    {
        try
        {
            if (qrLink is not null)
                db.VehicleQrTags.Add(qrLink);

            return await db.SaveWithConflictHandlingAsync(
                VehicleWriteStatus.Saved, Conflicts, ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return await db.Vehicles.AnyAsync(v => v.Id == vehicle.Id, ct)
                ? VehicleWriteStatus.ConcurrentChange
                : VehicleWriteStatus.VehicleNotFound;
        }
        catch (DbUpdateException e) when (
            e.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.ForeignKeyViolation,
                ConstraintName: CustomerForeignKey
            })
        {
            return VehicleWriteStatus.CustomerNotFound;
        }
    }

    public Task<QrTag?> GetActiveQrTagAsync(Guid qrTagId, CancellationToken cancellationToken) =>
        db.QrTags.AsNoTracking().SingleOrDefaultAsync(
            tag => tag.Id == qrTagId && tag.IsActive, cancellationToken);

    public Task<Guid?> GetLinkedVehicleIdAsync(
        Guid tenantId, Guid qrTagId, CancellationToken cancellationToken) =>
        db.VehicleQrTags
            .Where(link => link.QrTagId == qrTagId && link.TenantId == tenantId)
            .Select(link => (Guid?)link.VehicleId)
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> GetLinkedVinsAsync(
        Guid qrTagId, CancellationToken cancellationToken) =>
        await SharedQrVehicles(qrTagId)
            .Where(vehicle => vehicle.Vin != null)
            .Select(vehicle => vehicle.Vin!)
            .Distinct().Take(2).ToListAsync(cancellationToken);

    private IQueryable<Vehicle> SharedQrVehicles(Guid qrTagId) =>
        from link in db.VehicleQrTags.IgnoreQueryFilters([OtoServisDbContext.TenantFilterName])
        join vehicle in db.Vehicles.IgnoreQueryFilters([OtoServisDbContext.TenantFilterName])
            on new { link.TenantId, Id = link.VehicleId }
            equals new { vehicle.TenantId, vehicle.Id }
        where link.QrTagId == qrTagId
        select vehicle;

    public async Task<QrLookupResponse?> LookupQrAsync(
    Guid tenantId,
    Guid qrTagId,
    CancellationToken cancellationToken)
    {
        var isActiveTag = await db.QrTags.AnyAsync(
            tag => tag.Id == qrTagId && tag.IsActive,
            cancellationToken);

        if (!isActiveTag)
            return null;

        // 1. Bu servis etiketi daha önce bağlamış mı?
        var localVehicle = await (
            from link in db.VehicleQrTags
            join vehicle in LocalVehicles(tenantId)
                on link.VehicleId equals vehicle.Id
            where link.QrTagId == qrTagId && link.TenantId == tenantId
            select new QrLookupResponse(
                qrTagId,
                vehicle.Id,
                vehicle.Brand,
                vehicle.Model,
                vehicle.ModelYear,
                vehicle.Vin,
                false,
                true)
        ).SingleOrDefaultAsync(cancellationToken);

        if (localVehicle is not null)
            return localVehicle;

        // 2. Yalnızca okutulan etikete doğrudan bağlı araçların
        // forma aktarılabilecek alanlarını oku.
        var sharedDetails = await SharedQrVehicles(qrTagId)
            .Select(vehicle => new
            {
                vehicle.Brand,
                vehicle.Model,
                vehicle.ModelYear,
                vehicle.Vin
            })
            .Distinct().ToListAsync(cancellationToken);

        var emptyForm = new QrLookupResponse(
            qrTagId, null, null, null, null, null);

        if (sharedDetails.Count == 0)
            return emptyForm;

        var vins = sharedDetails
            .Select(vehicle => vehicle.Vin)
            .OfType<string>()
            .Distinct()
            .ToArray();

        // Çelişkili şasilerden birini ustanın yerine seçme.
        if (vins.Length > 1)
            return emptyForm with { ConflictingVins = true };

        var vin = vins.SingleOrDefault();

        // 3. Bu serviste aynı şasiyle elle açılmış bir kayıt var mı?
        if (vin is not null)
        {
            var matchingVehicle = await LocalVehicles(tenantId)
                .Where(vehicle => vehicle.Vin == vin)
                .Select(vehicle => new QrLookupResponse(
                    qrTagId,
                    vehicle.Id,
                    vehicle.Brand,
                    vehicle.Model,
                    vehicle.ModelYear,
                    vehicle.Vin))
                .SingleOrDefaultAsync(cancellationToken);

            if (matchingVehicle is not null)
                return matchingVehicle;
        }

        // 4. Yeni formda yalnızca kayıtların üzerinde anlaştığı alanları doldur.
        var first = sharedDetails[0];

        return new QrLookupResponse(
            qrTagId,
            LocalVehicleId: null,
            Brand: sharedDetails.All(v => v.Brand == first.Brand) ? first.Brand : null,
            Model: sharedDetails.All(v => v.Model == first.Model) ? first.Model : null,
            ModelYear: sharedDetails.All(v => v.ModelYear == first.ModelYear)
                ? first.ModelYear
                : null,
            Vin: vin);
    }
}
