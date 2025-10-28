using Microsoft.AspNetCore.Mvc;
using ReportService.Application.Interfaces;

namespace ReportService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IReportQueryService _svc;
    public ReportsController(IReportQueryService svc) => _svc = svc;

    [HttpGet("daily")]
    public async Task<IActionResult> Daily([FromQuery] DateTime? utcDay = null)
        => Ok(await _svc.DailyAsync((utcDay ?? DateTime.UtcNow).Date));



    [HttpGet("weekly")]
    public async Task<IActionResult> Weekly([FromQuery] DateTime? anyUtcInWeek = null)
    {
        var refDate = (anyUtcInWeek ?? DateTime.UtcNow).Date;
        // week starts Monday 00:00 UTC
        int delta = ((int)refDate.DayOfWeek + 6) % 7; 
        var start = refDate.AddDays(-delta);
        var end = start.AddDays(7);
        return Ok(await _svc.WeeklyAsync(start, end));
    }



    [HttpGet("monthly")]
    public async Task<IActionResult> Monthly([FromQuery] int? year = null, [FromQuery] int? month = null)
    {
        var now = DateTime.UtcNow;
        return Ok(await _svc.MonthlyAsync(year ?? now.Year, month ?? now.Month));
    }



    [HttpGet("yearly")]
    public async Task<IActionResult> Yearly([FromQuery] int? year = null)
    {
        var y = year ?? DateTime.UtcNow.Year;
        return Ok(await _svc.YearlyAsync(y));
    }
}
