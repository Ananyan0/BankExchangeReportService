using Microsoft.EntityFrameworkCore;
using ReportService.Application.Interfaces;
using ReportService.Infrastructure.Data;

namespace ReportService.Application.Services;

public class ReportQueryService : IReportQueryService
{
    private readonly ReportDbContext _db;
    public ReportQueryService(ReportDbContext db) => _db = db;

    public async Task<object> DailyAsync(DateTime utcDayStart)
    {
        var start = utcDayStart.Date;
        var end = start.AddDays(1);

        var count = await _db.ExchangeReports
            .Where(x => x.TimestampUtc >= start && x.TimestampUtc < end)
            .CountAsync();

        var totalUsd = await _db.ExchangeReports
            .Where(x => x.TimestampUtc >= start && x.TimestampUtc < end)
            .SumAsync(x => (decimal?)x.AmountUsd) ?? 0m;

        var totalAmd = await _db.ExchangeReports
            .Where(x => x.TimestampUtc >= start && x.TimestampUtc < end)
            .SumAsync(x => (decimal?)x.ResultAmd) ?? 0m;

        return new { date = start, count, totalUsd, totalAmd };
    }

    public async Task<object> WeeklyAsync(DateTime weekStartUtc, DateTime weekEndUtc)
    {
        var count = await _db.ExchangeReports
            .Where(x => x.TimestampUtc >= weekStartUtc && x.TimestampUtc < weekEndUtc)
            .CountAsync();

        var totalUsd = await _db.ExchangeReports
            .Where(x => x.TimestampUtc >= weekStartUtc && x.TimestampUtc < weekEndUtc)
            .SumAsync(x => (decimal?)x.AmountUsd) ?? 0m;

        var totalAmd = await _db.ExchangeReports
            .Where(x => x.TimestampUtc >= weekStartUtc && x.TimestampUtc < weekEndUtc)
            .SumAsync(x => (decimal?)x.ResultAmd) ?? 0m;

        return new { weekStartUtc, weekEndUtc, count, totalUsd, totalAmd };
    }

    public async Task<object> MonthlyAsync(int year, int month)
    {
        var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        var count = await _db.ExchangeReports.Where(x => x.TimestampUtc >= start && x.TimestampUtc < end).CountAsync();
        var totalUsd = await _db.ExchangeReports.Where(x => x.TimestampUtc >= start && x.TimestampUtc < end)
                         .SumAsync(x => (decimal?)x.AmountUsd) ?? 0m;
        var totalAmd = await _db.ExchangeReports.Where(x => x.TimestampUtc >= start && x.TimestampUtc < end)
                         .SumAsync(x => (decimal?)x.ResultAmd) ?? 0m;

        return new { year, month, count, totalUsd, totalAmd };
    }

    public async Task<object> YearlyAsync(int year)
    {
        var start = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddYears(1);

        var count = await _db.ExchangeReports.Where(x => x.TimestampUtc >= start && x.TimestampUtc < end).CountAsync();
        var totalUsd = await _db.ExchangeReports.Where(x => x.TimestampUtc >= start && x.TimestampUtc < end)
                         .SumAsync(x => (decimal?)x.AmountUsd) ?? 0m;
        var totalAmd = await _db.ExchangeReports.Where(x => x.TimestampUtc >= start && x.TimestampUtc < end)
                         .SumAsync(x => (decimal?)x.ResultAmd) ?? 0m;

        return new { year, count, totalUsd, totalAmd };
    }
}