/*
The total revenue generated from all deals within the selected date range.
SUM(Deal.Amount WHERE Deal.CloseDate BETWEEN StartDate AND EndDate)
*/
namespace Test21.Apps.Views;

public class TotalRevenueMetricView(DateTime fromDate, DateTime toDate) : ViewBase
{
    public override object Build()
    {
        var factory = UseService<Test21ContextFactory>();
        
        async Task<MetricRecord> CalculateTotalRevenue()
        {
            await using var db = factory.CreateDbContext();
            
            var currentPeriodRevenue = await db.Deals
                .Where(d => d.CloseDate >= fromDate && d.CloseDate <= toDate)
                .SumAsync(d => (double)(d.Amount ?? 0));
                
            var periodLength = toDate - fromDate;
            var previousFromDate = fromDate.AddDays(-periodLength.TotalDays);
            var previousToDate = fromDate.AddDays(-1);
            
            var previousPeriodRevenue = await db.Deals
                .Where(d => d.CloseDate >= previousFromDate && d.CloseDate <= previousToDate)
                .SumAsync(d => (double)(d.Amount ?? 0));

            if (previousPeriodRevenue == 0)
            {
                return new MetricRecord(
                    MetricFormatted: currentPeriodRevenue.ToString("C0"),
                    TrendComparedToPreviousPeriod: null,
                    GoalAchieved: null,
                    GoalFormatted: null
                );
            }
            
            double? trend = (currentPeriodRevenue - previousPeriodRevenue) / previousPeriodRevenue;
            var goal = previousPeriodRevenue * 1.1;
            double? goalAchievement = goal > 0 ? (double?)(currentPeriodRevenue / goal ): null;
            
            return new MetricRecord(
                MetricFormatted: currentPeriodRevenue.ToString("C0"),
                TrendComparedToPreviousPeriod: trend,
                GoalAchieved: goalAchievement,
                GoalFormatted: goal.ToString("C0")
            );
        }

        return new MetricView(
            "Total Revenue",
            Icons.DollarSign,
            CalculateTotalRevenue
        );
    }
}