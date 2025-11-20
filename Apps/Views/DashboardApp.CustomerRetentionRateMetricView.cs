/*
The percentage of customers with repeat deals within the selected date range.
(COUNT(DISTINCT Deal.CustomerId WHERE Deal.CreatedAt BETWEEN StartDate AND EndDate AND Deal.CustomerId IN (SELECT CustomerId FROM Deal GROUP BY CustomerId HAVING COUNT(Id) > 1)) / COUNT(DISTINCT Deal.CustomerId WHERE Deal.CreatedAt BETWEEN StartDate AND EndDate)) * 100
*/
namespace Test21.Apps.Views;

public class CustomerRetentionRateMetricView(DateTime fromDate, DateTime toDate) : ViewBase
{
    public override object Build()
    {
        var factory = UseService<Test21ContextFactory>();
        
        async Task<MetricRecord> CalculateCustomerRetentionRate()
        {
            await using var db = factory.CreateDbContext();
            
            var currentPeriodDeals = await db.Deals
                .Where(d => d.CreatedAt >= fromDate && d.CreatedAt <= toDate)
                .ToListAsync();
            
            var currentPeriodCustomerIds = currentPeriodDeals
                .Select(d => d.CustomerId)
                .Distinct()
                .ToList();
            
            var currentPeriodRetainedCustomerIds = currentPeriodDeals
                .GroupBy(d => d.CustomerId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();
            
            var currentRetentionRate = currentPeriodCustomerIds.Count > 0
                ? (double)currentPeriodRetainedCustomerIds.Count / currentPeriodCustomerIds.Count * 100
                : 0.0;
            
            var periodLength = toDate - fromDate;
            var previousFromDate = fromDate.AddDays(-periodLength.TotalDays);
            var previousToDate = fromDate.AddDays(-1);
            
            var previousPeriodDeals = await db.Deals
                .Where(d => d.CreatedAt >= previousFromDate && d.CreatedAt <= previousToDate)
                .ToListAsync();
            
            var previousPeriodCustomerIds = previousPeriodDeals
                .Select(d => d.CustomerId)
                .Distinct()
                .ToList();
            
            var previousPeriodRetainedCustomerIds = previousPeriodDeals
                .GroupBy(d => d.CustomerId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();
            
            double? previousRetentionRate = previousPeriodCustomerIds.Count > 0
                ? (double?)((double)previousPeriodRetainedCustomerIds.Count / previousPeriodCustomerIds.Count * 100
)                : null;

            if (previousRetentionRate == null || previousRetentionRate == 0)
            {
                return new MetricRecord(
                    MetricFormatted: currentRetentionRate.ToString("N2") + "%",
                    TrendComparedToPreviousPeriod: null,
                    GoalAchieved: null,
                    GoalFormatted: null
                );
            }
            
            double? trend = (currentRetentionRate - previousRetentionRate.Value) / previousRetentionRate.Value;
            var goal = previousRetentionRate.Value * 1.1;
            double? goalAchievement = goal > 0 ? currentRetentionRate / goal : null;
            
            return new MetricRecord(
                MetricFormatted: currentRetentionRate.ToString("N2") + "%",
                TrendComparedToPreviousPeriod: trend,
                GoalAchieved: goalAchievement,
                GoalFormatted: goal.ToString("N2") + "%"
            );
        }

        return new MetricView(
            "Customer Retention Rate",
            Icons.Repeat,
            CalculateCustomerRetentionRate
        );
    }
}