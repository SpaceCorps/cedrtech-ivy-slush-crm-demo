/*
The average value of deals closed within the selected date range.
AVG(Deal.Amount WHERE Deal.DealStatus.Name = 'Closed' AND Deal.CloseDate BETWEEN StartDate AND EndDate)
*/
namespace Test21.Apps.Views;

public class AverageDealValueMetricView(DateTime fromDate, DateTime toDate) : ViewBase
{
    public override object Build()
    {
        var factory = UseService<Test21ContextFactory>();
        
        async Task<MetricRecord> CalculateAverageDealValue()
        {
            await using var db = factory.CreateDbContext();
            
            var currentPeriodDeals = await db.Deals
                .Where(d => d.DealStatus.Name == "Closed" && d.CloseDate >= fromDate && d.CloseDate <= toDate)
                .ToListAsync();
                
            var currentAverageDealValue = currentPeriodDeals.Any()
                ? currentPeriodDeals.Average(d => (double)d.Amount!.Value)
                : 0.0;

            var periodLength = toDate - fromDate;
            var previousFromDate = fromDate.AddDays(-periodLength.TotalDays);
            var previousToDate = fromDate.AddDays(-1);
            
            var previousPeriodDeals = await db.Deals
                .Where(d => d.DealStatus.Name == "Closed" && d.CloseDate >= previousFromDate && d.CloseDate <= previousToDate)
                .ToListAsync();
                
            var previousAverageDealValue = previousPeriodDeals.Any()
                ? previousPeriodDeals.Average(d => (double)d.Amount!.Value)
                : 0.0;

            double? trend = null;
            if (previousAverageDealValue > 0)
            {
                trend = (currentAverageDealValue - previousAverageDealValue) / previousAverageDealValue;
            }

            var goal = previousAverageDealValue * 1.1;
            double? goalAchievement = goal > 0 ? (double?)(currentAverageDealValue / goal ): null;
            
            return new MetricRecord(
                MetricFormatted: currentAverageDealValue.ToString("C0"),
                TrendComparedToPreviousPeriod: trend,
                GoalAchieved: goalAchievement,
                GoalFormatted: goal.ToString("C0")
            );
        }

        return new MetricView(
            "Average Deal Value",
            null,
            CalculateAverageDealValue
        );
    }
}