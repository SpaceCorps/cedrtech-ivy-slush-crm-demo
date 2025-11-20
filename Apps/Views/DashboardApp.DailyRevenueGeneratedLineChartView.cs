/*
Displays the total revenue generated from deals closed each day.
SELECT CloseDate AS Date, SUM(Amount) AS Revenue FROM Deal WHERE CloseDate BETWEEN @StartDate AND @EndDate AND DealStatus.Name = 'Closed' GROUP BY CloseDate ORDER BY CloseDate
*/
namespace Test21.Apps.Views;

public class DailyRevenueGeneratedLineChartView(DateTime startDate, DateTime endDate) : ViewBase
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
                var data = await db.Deals
                    .Where(d => d.CloseDate.HasValue && d.CloseDate.Value >= startDate && d.CloseDate.Value <= endDate && d.DealStatus.Name == "Closed")
                    .GroupBy(d => d.CloseDate.Value.Date)
                    .Select(g => new
                    {
                        Date = g.Key.ToString("d MMM"),
                        Revenue = g.Sum(d => (double)(d.Amount ?? 0))
                    })
                    .ToListAsync();

                chart.Set(data.ToLineChart(
                    e => e.Date,
                    [e => e.Sum(f => f.Revenue)],
                    LineChartStyles.Dashboard));
            }
            catch (Exception ex)
            {
                exception.Set(ex);
            }
        }, []);

        var card = new Card().Title("Daily Revenue Generated").Height(Size.Units(80));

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