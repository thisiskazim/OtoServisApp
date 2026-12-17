using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtoServis.Api.Errors;
using OtoServis.Application.Common.Pagination;
using OtoServis.Application.Vehicles;
using OtoServis.Domain.Entities;

namespace OtoServis.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/vehicles")]
public sealed class VehiclesController(VehicleHandler handler) : ControllerBase
{
    [HttpGet(Name = "listVehicles")]
    public async Task<ActionResult<PagedResponse<VehicleResponse>>> List(
        CancellationToken cancellationToken,
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        [FromQuery] string? vin = null)
    {
        if (vin != null)
        {
            try { vin = Vehicle.NormalizeVin(vin); }
            catch (ArgumentException)
            {
                ModelState.AddModelError("vin", "Geçerli bir 17 karakterli şasi numarası girin.");
                return ValidationProblem(ModelState);
            }
        }

        return Ok(await handler.ListAsync(vin, page, pageSize, cancellationToken));
    }

    [HttpGet("{id:guid}", Name = "getVehicle")]
    public async Task<ActionResult<VehicleResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await handler.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost(Name = "createVehicle")]
    public async Task<IResult> Create(VehicleRequest request, CancellationToken cancellationToken)
    {
        var errors = VehicleRequestValidator.Validate(request);
        if (errors.Count > 0)
            return Results.ValidationProblem(errors);

        var result = await handler.CreateAsync(request, cancellationToken);
        return result is { Status: VehicleWriteStatus.Saved, Vehicle: { } vehicle }
            ? Results.CreatedAtRoute("getVehicle", new { id = vehicle.Id }, vehicle)
            : WriteProblem(result.Status);
    }

    [HttpPut("{id:guid}", Name = "updateVehicle")]
    public async Task<IResult> Update(Guid id, VehicleRequest request, CancellationToken cancellationToken)
    {
        var errors = VehicleRequestValidator.Validate(request);
        if (errors.Count > 0)
            return Results.ValidationProblem(errors);

        var result = await handler.UpdateAsync(id, request, cancellationToken);
        return result is { Status: VehicleWriteStatus.Saved, Vehicle: { } vehicle }
            ? Results.Ok(vehicle) : WriteProblem(result.Status);
    }

    [HttpGet("qr/{qrTagId:guid}", Name = "lookupVehicleQr")]
    public async Task<ActionResult<QrLookupResponse>> LookupQr(
    Guid qrTagId,
    CancellationToken cancellationToken)
    {
        var result = await handler.LookupQrAsync(qrTagId, cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    private static IResult WriteProblem(VehicleWriteStatus status) => status switch
    {
        VehicleWriteStatus.CustomerNotFound => Results.Problem(statusCode: 404, title: "Müşteri bulunamadı."),
        VehicleWriteStatus.VehicleNotFound => Results.Problem(statusCode: 404, title: "Araç bulunamadı."),
        VehicleWriteStatus.PlateAlreadyInUse => ApiProblems.Conflict("plateNumber", "Bu plaka servisinizde zaten kayıtlı."),
        VehicleWriteStatus.VinAlreadyInUse => ApiProblems.Conflict("vin", "Bu şasi numarası servisinizde zaten kayıtlı."),
        VehicleWriteStatus.ConcurrentChange => Results.Problem(statusCode: 409, title: "Araç değiştirildi. Güncel kaydı açıp tekrar deneyin."),
        VehicleWriteStatus.QrUnavailable =>
            Results.ValidationProblem(
                new Dictionary<string, string[]>
                {
                    ["qrTagId"] = ["QR etiketi bulunamadı veya pasif."]
                },
                statusCode: StatusCodes.Status404NotFound),

        VehicleWriteStatus.QrConflict =>
                ApiProblems.Conflict(
                    "qrTagId",
                    "QR etiketi bu araçla uyuşmuyor. Anahtarı yeniden sorgulayın."),
        _ => throw new InvalidOperationException($"Beklenmeyen araç kayıt sonucu: {status}")
    };
}
