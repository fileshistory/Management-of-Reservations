namespace MOR.Domain.Entities;

/// <summary>
/// Represents a pricing rule that applies during a specific time interval.
///
/// A rate rule defines a time range and a price multiplier that can be used
/// to adjust the base hourly rental price of a hall.
/// </summary>
public class RateRule
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    
    /// <summary>
    /// Gets or sets the start of the time interval during which this rule applies.
    /// </summary>
    public TimeOnly StartTime { get; set; }
    
    /// <summary>
    /// Gets or sets the end of the time interval during which this rule applies.
    /// </summary>
    public TimeOnly EndTime { get; set; }
    
    /// <summary>
    /// Gets or sets the multiplier applied to the base hourly rental price.
    ///
    /// For example:
    /// <list type="bullet">
    /// <item><description><c>1.0</c> - base price (no adjustment).</description></item>
    /// <item><description><c>1.5</c> - increases the price by 50%.</description></item>
    /// <item><description><c>0.8</c> - reduces the price by 20%.</description></item>
    /// </list>
    /// </summary>
    public decimal Multiplier { get; set; }
}