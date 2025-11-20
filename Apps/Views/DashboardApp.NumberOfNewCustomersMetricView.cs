/*
The total number of new customers added within the selected date range.
COUNT(Customer.Id WHERE Customer.CreatedAt BETWEEN StartDate AND EndDate)
*/
namespace Test21.Apps.Views;

public class NumberOfNewCustomersMetricView(DateTime fromDate, DateTime toDate) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        
        async Task<MetricRecord> CalculateNewCustomers()
        {
            await using var db = factory.CreateDbContext();
            
            var currentPeriodNewCustomers = await db.Customers
                .Where(c => c.CreatedAt >= fromDate && c.CreatedAt <= toDate)
                .CountAsync();
                
            var periodLength = toDate - fromDate;
            var previousFromDate = fromDate.AddDays(-periodLength.TotalDays);
            var previousToDate = fromDate.AddDays(-1);
            
            var previousPeriodNewCustomers = await db.Customers
                .Where(c => c.CreatedAt >= previousFromDate && c.CreatedAt <= previousToDate)
                .CountAsync();

            if (previousPeriodNewCustomers == 0)
            {
                return new MetricRecord(
                    MetricFormatted: currentPeriodNewCustomers.ToString("N0"),
                    TrendComparedToPreviousPeriod: null,
                    GoalAchieved: null,
                    GoalFormatted: null
                );
            }
            
            double? trend = ((double)currentPeriodNewCustomers - previousPeriodNewCustomers) / previousPeriodNewCustomers;
            var goal = previousPeriodNewCustomers * 1.1;
            double? goalAchievement = goal > 0 ? (double?)(currentPeriodNewCustomers / goal ): null;
            
            return new MetricRecord(
                MetricFormatted: currentPeriodNewCustomers.ToString("N0"),
                TrendComparedToPreviousPeriod: trend,
                GoalAchieved: goalAchievement,
                GoalFormatted: goal.ToString("N0")
            );
        }

        return new MetricView(
            "Number of New Customers",
            Icons.UserPlus,
            CalculateNewCustomers
        );
    }
}