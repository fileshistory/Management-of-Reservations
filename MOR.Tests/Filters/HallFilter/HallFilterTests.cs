using MOR.Application.Filters.Halls;
using MOR.Application.Filters.Halls.Interfaces;
using MOR.Application.Models.Queries;

namespace MOR.Tests.Filters.HallFilter;

[TestFixture]
public class HallCapacityFilterTests
{
    [Test]
    [TestCaseSource(nameof(CombinedFiltersTestCases))]
    public void Apply_ShouldFilter(
        IEnumerable<(IHallFilter, GetHallsQuery)> filters,
        int expectedCount)
    {
        // Arrange
        var query = TestData.Halls.AsQueryable();

        // Act
        foreach (var (filter, request) in filters)
        {
            filter.Apply(ref query, request);
        }

        var result = query.ToList();

        // Assert
        Assert.That(result, Has.Count.EqualTo(expectedCount));
    }
    
    private static IEnumerable<TestCaseData> CombinedFiltersTestCases => new List<TestCaseData>
    {
        new (
            new List<(IHallFilter, GetHallsQuery)>
            {
                (new HallCapacityFilter(), new GetHallsQuery { Capacity = 100 }),
            },
            6
        ),
        new (
            new List<(IHallFilter, GetHallsQuery)>
            {
                (new HallPageFilter(), new GetHallsQuery { Page = 2, PerPage = 9 }),
            },
            1
        ),
        new (
            new List<(IHallFilter, GetHallsQuery)>
            {
                (new HallPageFilter(), new GetHallsQuery { Page = 2, PerPage = 4 }),
            },
            4
        ),
        new (
            new List<(IHallFilter, GetHallsQuery)>
            {
                (new HallDateTimeRangeFilter(), new GetHallsQuery
                {
                    Date = new DateOnly(2026, 12, 12), StartTime = new TimeOnly(12, 00), EndTime = new TimeOnly(14, 00) 
                }),
            },
            9
        ),
        new (
            new List<(IHallFilter, GetHallsQuery)>
            {
                (new HallDateTimeRangeFilter(), new GetHallsQuery
                {
                    Date = new DateOnly(2026, 12, 12), StartTime = new TimeOnly(08, 00), EndTime = new TimeOnly(20, 00) 
                }),
            },
            8
        ),
        new (
            new List<(IHallFilter, GetHallsQuery)>
            {
                (new HallExtrasFilter(), new GetHallsQuery
                {
                    Services = [TestData.Extras.Extra1]
                }),
            },
            8
        ),
        new (
            new List<(IHallFilter, GetHallsQuery)>
            {
                (new HallExtrasFilter(), new GetHallsQuery
                {
                    Services = [TestData.Extras.Extra3]
                }),
            },
            9
        ),
        new (
            new List<(IHallFilter, GetHallsQuery)>
            {
                (new HallExtrasFilter(), new GetHallsQuery
                {
                    Services = [TestData.Extras.Extra2]
                }),
                (new HallPageFilter(), new GetHallsQuery
                {
                    Page = 2, PerPage = 5
                }),
                (new HallCapacityFilter(), new GetHallsQuery
                {
                    Capacity = 100
                }),
            },
            2
        ),
    };
}