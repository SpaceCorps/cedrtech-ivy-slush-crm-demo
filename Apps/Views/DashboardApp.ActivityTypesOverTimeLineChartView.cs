/*
Shows the daily count of activities grouped by activity type.
SELECT ActivityDate AS Date, ActivityType.Name AS TypeName, COUNT(Activity.Id) AS ActivityCount FROM Activity JOIN ActivityType ON Activity.ActivityTypeId = ActivityType.Id WHERE Activity.ActivityDate BETWEEN @StartDate AND @EndDate GROUP BY ActivityDate, ActivityType.Name ORDER BY ActivityDate
*/
namespace Test21.Apps.Views;

public class ActivityTypesOverTimeLineChartView(DateTime startDate, DateTime endDate) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var chart = UseState<object?>((object?)null);
        var exception = UseState<Exception?>((Exception?)null);

        this.UseEffect(async () =>
        {
            try
            {
                var db = factory.CreateDbContext();

                var data = await db.Activities
                    .Where(a => a.ActivityDate >= startDate && a.ActivityDate <= endDate)
                    .GroupBy(a => new { a.ActivityDate.Date, a.ActivityType.Name })
                    .Select(g => new
                    {
                        Date = g.Key.Date.ToString("d MMM"),
                        TypeName = g.Key.Name,
                        ActivityCount = g.Count()
                    })
                    .ToListAsync();

                chart.Set(data.ToLineChart(
                    e => e.Date,
                    [e => e.Sum(f => (double)f.ActivityCount)],
                    LineChartStyles.Dashboard));
            }
            catch (Exception ex)
            {
                exception.Set(ex);
            }
        }, []);

        var card = new Card().Title("Activity Types Over Time").Height(Size.Units(80));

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