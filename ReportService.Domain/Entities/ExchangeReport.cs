namespace ReportService.Domain.Entities;

public class ExchangeReport
{
    public int Id { get; set; }
    public decimal AmountUsd { get; set; }
    public decimal RateUsdToAmd { get; set; }
    public decimal ResultAmd { get; set; }
    public DateTime TimestampUtc { get; set; }
}
