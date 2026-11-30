using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtoServis.Application.Customers;

namespace OtoServis.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/customers")]
public sealed class CustomersController(CustomersHandler customersHandler) : ControllerBase
{
    [HttpPost(Name = "createCustomer")]
    [HttpPost("~/musteriler", Name = "customersTenant")]
    public async Task<ActionResult<CustomerResponse>> Create(
        [FromBody] CustomerRequest request, CancellationToken cancellationToken)
    {
        var errors = CustomersRequestValidator.Validate(request);
        if (errors.Count > 0)
        {
            var problem = new ValidationProblemDetails(errors) { Title = "Kayıt bilgilerini kontrol edin." };
            return ValidationProblem(problem);
        }

        var customer = await customersHandler.HandleAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpGet("{id:guid}", Name = "getCustomer")]
    public async Task<ActionResult<CustomerResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var customer = await customersHandler.GetByIdAsync(id, cancellationToken);
        if (customer is null)
            return NotFound();

        return Ok(customer);
    }
}
