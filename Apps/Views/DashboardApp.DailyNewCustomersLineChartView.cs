/*
Tracks the number of new customers added each day.
SELECT CreatedAt AS Date, COUNT(Id) AS NewCustomers FROM Customer WHERE CreatedAt BETWEEN @StartDate AND @EndDate GROUP BY CreatedAt ORDER BY CreatedAt
*/
namespace Test21.Apps.Views;

public class DailyNewCustomersLineChartView(DateTime startDate, DateTime endDate) : ViewBase
{
    public override object Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var chart = UseState<object?>((object?)null);
        var exception = UseState<Exception?>((Exception?)null);

        this.UseEffect(async () =>
        {
            try
            {
                var db = factory.CreateDbContext();
                var data = await db.Customers
                    .Where(c => c.CreatedAt >= startDate && c.CreatedAt <= endDate)
                    .GroupBy(c => c.CreatedAt.Date)
                    .Select(g => new
                    {
                        Date = g.Key.ToString("d MMM"),
                        NewCustomers = g.Count()
                    })
                    .ToListAsync();

                chart.Set(data.ToLineChart(
                    e => e.Date,
                    [e => e.Sum(f => (double)f.NewCustomers)],
                    LineChartStyles.Dashboard));
            }
            catch (Exception ex)
            {
                exception.Set(ex);
            }
        }, []);

        var card = new Card().Title("Daily New Customers").Height(Size.Units(80));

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