/*
Breakdown of activities by communication source.
SELECT CommunicationSource.Name AS SourceName, COUNT(Activity.Id) AS ActivityCount FROM Activity JOIN CommunicationSource ON Activity.CommunicationSourceId = CommunicationSource.Id WHERE Activity.ActivityDate BETWEEN @StartDate AND @EndDate GROUP BY CommunicationSource.Name
*/
namespace Test21.Apps.Views;

public class CommunicationSourceUsagePieChartView(DateTime startDate, DateTime endDate) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var chart = UseState<object?>((object?)null!);
        var exception = UseState<Exception?>((Exception?)null!);

        this.UseEffect(async () =>
        {
            try
            {
                var db = factory.CreateDbContext();
                var data = await db.Activities
                    .Where(a => a.ActivityDate >= startDate && a.ActivityDate <= endDate)
                    .GroupBy(a => a.CommunicationSource.Name)
                    .Select(g => new
                    {
                        SourceName = g.Key,
                        ActivityCount = g.Count()
                    })
                    .ToListAsync();

                var totalActivities = data.Sum(d => (double)d.ActivityCount);

                PieChartTotal total = new(Format.Number(@"[<1000]0;[<10000]0.0,""K"";0,""K""", totalActivities), "Activities");

                chart.Set(data.ToPieChart(
                    dimension: d => d.SourceName,
                    measure: d => d.Sum(x => (double)x.ActivityCount),
                    PieChartStyles.Dashboard,
                    total));
            }
            catch (Exception ex)
            {
                exception.Set(ex);
            }
        }, []);

        var card = new Card().Title("Communication Source Usage").Height(Size.Units(80));

        if (exception.Value != null)
        {
            return card | new ErrorTeaserView(exception.Value);
        }

        if (chart.Value == null)
        {
            return card | new Skeleton();
        }

        return card | chart.Value;
    }
}