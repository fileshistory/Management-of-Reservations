namespace MOR.Application.Models.Queries;

public record ReportQuery
{
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }
}
