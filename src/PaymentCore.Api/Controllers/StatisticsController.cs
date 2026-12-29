using Microsoft.AspNetCore.Mvc;
using PaymentCore.Application.Statistics;
using System.ComponentModel.DataAnnotations;

namespace PaymentCore.Api.Controllers;

[ApiController]
[Route("statistics")]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticService _service;

    public StatisticsController(IStatisticService service)
    {
        _service = service;
    }

    [HttpGet("{accountId}/monthly-expenses")]
    public async Task<IActionResult> GetMonthlyExpensesAsync(Guid accountId, [FromQuery, Required]DateOnly? startDate, [FromQuery, Required]DateOnly? endDate)
    {
        if(startDate is null || endDate is null)
        {
            return BadRequest();
        }
        
        var expenses = await _service.GetMonthlyExpensesAsync(accountId, startDate.Value, endDate.Value);
        return Ok(expenses);
    }
}