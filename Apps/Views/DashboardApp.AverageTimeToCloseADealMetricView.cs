/*
The average time taken to close deals within the selected date range.
AVG(DATEDIFF(Day, Deal.CreatedAt, Deal.CloseDate) WHERE Deal.DealStatus.Name = 'Closed' AND Deal.CloseDate BETWEEN StartDate AND EndDate)
*/
namespace Test21.Apps.Views;

public class AverageTimeToCloseADealMetricView(DateTime fromDate, DateTime toDate) : ViewBase
{
    public override object Build()
    {
        var factory = UseService<Test21ContextFactory>();

        async Task<MetricRecord> CalculateAverageTimeToCloseADeal()
        {
            await using var db = factory.CreateDbContext();

            var currentPeriodDeals = await db.Deals
                .Where(d => d.DealStatus.Name == "Closed" && d.CloseDate >= fromDate && d.CloseDate <= toDate)
                .ToListAsync();

            var currentAverageTime = currentPeriodDeals.Any()
                ? currentPeriodDeals.Average(d => (d.CloseDate!.Value - d.CreatedAt).TotalDays)
                : 0.0;

            var periodLength = toDate - fromDate;
            var previousFromDate = fromDate.AddDays(-periodLength.TotalDays);
            var previousToDate = fromDate.AddDays(-1);

            var previousPeriodDeals = await db.Deals
                .Where(d => d.DealStatus.Name == "Closed" && d.CloseDate >= previousFromDate && d.CloseDate <= previousToDate)
                .ToListAsync();

            var previousAverageTime = previousPeriodDeals.Any()
                ? previousPeriodDeals.Average(d => (d.CloseDate!.Value - d.CreatedAt).TotalDays)
                : 0.0;

            double? trend = previousAverageTime > 0
                ? (double?)((currentAverageTime - previousAverageTime) / previousAverageTime
)                : null;

            var goal = previousAverageTime * 0.9;
            double? goalAchievement = goal > 0 ? currentAverageTime / goal : null;

            return new MetricRecord(
                MetricFormatted: currentAverageTime.ToString("N2") + " days",
                TrendComparedToPreviousPeriod: trend,
                GoalAchieved: goalAchievement,
                GoalFormatted: goal.ToString("N2") + " days"
            );
        }

        return new MetricView(
            "Average Time to Close a Deal",
            Icons.Clock,
            CalculateAverageTimeToCloseADeal
        );
    }
}