using Microsoft.AspNetCore.Mvc;
using CustomerApi.Models;

namespace CustomerApi.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private static readonly List<CustomerDto> Customers = new()
    {
        new CustomerDto
        {
            CustomerName = "John Doe",
            AccountNumber = "ACC123",
            Status = "Active"
        },
        new CustomerDto
        {
            CustomerName = "Jane Smith",
            AccountNumber = "ACC456",
            Status = "Inactive"
        }
    };

    [HttpGet("{accountNumber}")]
    public IActionResult GetCustomer(string accountNumber)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            return BadRequest("Account number is required.");

        var customer = Customers
            .FirstOrDefault(c => c.AccountNumber == accountNumber);

        if (customer == null)
            return NotFound("Customer not found.");

        return Ok(customer);
    }
}
