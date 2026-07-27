namespace MOR.Application.Models.Queries;

public record GetHallsQuery
{
    public int Page { get; set; } = 1;
    public int PerPage { get; set; } = 1;
    
    public DateOnly? Date { get; set; }
    
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    
    public int? Capacity { get; set; }
    
    public ICollection<Guid> Services { get; set; } = [];
}