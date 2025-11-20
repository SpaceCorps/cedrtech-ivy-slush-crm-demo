/*
The total number of deals that were successfully closed within the selected date range.
COUNT(Deal.Id WHERE Deal.DealStatus.Name = 'Closed' AND Deal.CloseDate BETWEEN StartDate AND EndDate)
*/
namespace Test21.Apps.Views;

public class NumberOfClosedDealsMetricView(DateTime fromDate, DateTime toDate) : ViewBase
{
    public override object Build()
    {
        var factory = UseService<Test21ContextFactory>();
        
        async Task<MetricRecord> CalculateNumberOfClosedDeals()
        {
            await using var db = factory.CreateDbContext();
            
            var currentPeriodClosedDeals = await db.Deals
                .Where(d => d.DealStatus.Name == "Closed" && d.CloseDate >= fromDate && d.CloseDate <= toDate)
                .CountAsync();
                
            var periodLength = toDate - fromDate;
            var previousFromDate = fromDate.AddDays(-periodLength.TotalDays);
            var previousToDate = fromDate.AddDays(-1);
            
            var previousPeriodClosedDeals = await db.Deals
                .Where(d => d.DealStatus.Name == "Closed" && d.CloseDate >= previousFromDate && d.CloseDate <= previousToDate)
                .CountAsync();

            if (previousPeriodClosedDeals == 0)
            {
                return new MetricRecord(
                    MetricFormatted: currentPeriodClosedDeals.ToString("N0"),
                    TrendComparedToPreviousPeriod: null,
                    GoalAchieved: null,
                    GoalFormatted: null
                );
            }
            
            double? trend = ((double)currentPeriodClosedDeals - previousPeriodClosedDeals) / previousPeriodClosedDeals;
            
            var goal = previousPeriodClosedDeals * 1.1;
            double? goalAchievement = goal > 0 ? (double?)(currentPeriodClosedDeals / goal ): null;
            
            return new MetricRecord(
                MetricFormatted: currentPeriodClosedDeals.ToString("N0"),
                TrendComparedToPreviousPeriod: trend,
                GoalAchieved: goalAchievement,
                GoalFormatted: goal.ToString("N0")
            );
        }

        return new MetricView(
            "Number of Closed Deals",
            null,
            CalculateNumberOfClosedDeals
        );
    }
}