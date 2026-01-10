using Microsoft.AspNetCore.Mvc;
using CustomerApi.Models;

namespace CustomerApi.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    [HttpGet("{accountNumber}")]
    public IActionResult GetTransactions(string accountNumber)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            return BadRequest("Invalid account number.");

        var transactions = Enumerable.Range(1, 10).Select(i =>
            new TransactionDto
            {
                TransactionId = i,
                Date = DateTime.UtcNow.AddDays(-i),
                Amount = 1000 + i * 100,
                Type = i % 2 == 0 ? "Debit" : "Credit"
            }).ToList();

        return Ok(transactions);
    }
}
