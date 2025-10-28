namespace ReportService.Application.Interfaces;

public interface IReportQueryService
{
    Task<object> DailyAsync(DateTime utcDayStart);
    Task<object> WeeklyAsync(DateTime weekStartUtc, DateTime weekEndUtc);
    Task<object> MonthlyAsync(int year, int month);
    Task<object> YearlyAsync(int year);
}
