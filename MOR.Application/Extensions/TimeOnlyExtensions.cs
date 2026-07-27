namespace MOR.Application.Extensions;

public static class TimeOnlyExtensions
{
    public static TimeOnly Max(TimeOnly timeA, TimeOnly timeB)
    {
        return timeA >= timeB ? timeA : timeB;
    }
    
    public static TimeOnly Min(TimeOnly timeA, TimeOnly timeB)
    {
        return timeA >= timeB ? timeB : timeA;
    }
}