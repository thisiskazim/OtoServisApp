using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtoServis.Api.Errors;
using OtoServis.Application.Common.Pagination;
using OtoServis.Application.Customers;
using OtoServis.Application.Customers.Liste;

namespace OtoServis.Api.Controllers;

    [ApiController]
    [Authorize]
    [Route("api/v1/customers")]
    public sealed class CustomersController(CustomersHandler customersHandler) : ControllerBase
    {
        [HttpPost(Name = "createCustomer")]
        [HttpPost("~/musteriler", Name = "customersTenant")]
        [ProducesResponseType<CustomerResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<IResult> Create(
        [FromBody] CustomerRequest request, CancellationToken cancellationToken)
    {
        var errors = CustomersRequestValidator.Validate(request);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors, title: "Kayıt bilgilerini kontrol edin.");
        }

        var customer = await customersHandler.TryAddAsync(request, cancellationToken);
        if (customer is null)
            return ApiProblems.Conflict("phone", "Bu telefon numarasıyla kayıtlı bir müşteri zaten var.");

        return Results.CreatedAtRoute("getCustomer", new { id = customer.Id }, customer);
    }

    [HttpGet("{id:guid}", Name = "getCustomer")]
    public async Task<ActionResult<CustomerResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var customer = await customersHandler.GetByIdAsync(id, cancellationToken);
        if (customer is null)
            return NotFound();

        return Ok(customer);
    }

    [HttpPut("{id:guid}", Name = "updateCustomer")]
    public async Task<IResult> Update(
    Guid id,
    [FromBody] CustomerRequest request,
    CancellationToken cancellationToken)
    {
        var errors = CustomersRequestValidator.Validate(request);

        if (errors.Count > 0)
            return Results.ValidationProblem(errors, title: "Müşteri bilgilerini kontrol edin.");

        var result = await customersHandler.UpdateAsync(id, request, cancellationToken);

        return result switch
        {
            UpdateCustomerResult.Updated =>
                Results.NoContent(),

            UpdateCustomerResult.NotFound =>
                Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Müşteri bulunamadı."),

            UpdateCustomerResult.PhoneAlreadyInUse =>
                ApiProblems.Conflict("phone", "Bu telefon numarasıyla kayıtlı bir müşteri zaten var."),

            _ => throw new InvalidOperationException($"Bilinmeyen güncelleme sonucu: {result}")
        };
    }

    [HttpGet("summary", Name = "getCustomerSummary")]
    public Task<CustomerSummary> GetSummary(CancellationToken cancellationToken) =>
        customersHandler.GetSummaryAsync(cancellationToken);

    [HttpGet(Name = "listCustomers")]
    public Task<PagedResponse<CustomerListItem>> List(
    [FromQuery] ListCustomersQuery query,
    CancellationToken cancellationToken)
    {
        return customersHandler.ListAsync(query, cancellationToken);
    }


}
