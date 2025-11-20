/*
The total number of activities logged by agents within the selected date range.
COUNT(Activity.Id WHERE Activity.ActivityDate BETWEEN StartDate AND EndDate)
*/
namespace Test21.Apps.Views;

public class NumberOfActivitiesLoggedMetricView(DateTime fromDate, DateTime toDate) : ViewBase
{
    public override object Build()
    {
        var factory = UseService<Test21ContextFactory>();

        async Task<MetricRecord> CalculateNumberOfActivitiesLogged()
        {
            await using var db = factory.CreateDbContext();

            var currentPeriodActivities = await db.Activities
                .Where(a => a.ActivityDate >= fromDate && a.ActivityDate <= toDate)
                .CountAsync();

            var periodLength = toDate - fromDate;
            var previousFromDate = fromDate.AddDays(-periodLength.TotalDays);
            var previousToDate = fromDate.AddDays(-1);

            var previousPeriodActivities = await db.Activities
                .Where(a => a.ActivityDate >= previousFromDate && a.ActivityDate <= previousToDate)
                .CountAsync();

            if (previousPeriodActivities == 0)
            {
                return new MetricRecord(
                    MetricFormatted: currentPeriodActivities.ToString("N0"),
                    TrendComparedToPreviousPeriod: null,
                    GoalAchieved: null,
                    GoalFormatted: null
                );
            }

            double? trend = ((double)currentPeriodActivities - previousPeriodActivities) / previousPeriodActivities;

            var goal = previousPeriodActivities * 1.1;
            double? goalAchievement = goal > 0 ? (double?)(currentPeriodActivities / goal ): null;

            return new MetricRecord(
                MetricFormatted: currentPeriodActivities.ToString("N0"),
                TrendComparedToPreviousPeriod: trend,
                GoalAchieved: goalAchievement,
                GoalFormatted: goal.ToString("N0")
            );
        }

        return new MetricView(
            "Number of Activities Logged",
            Icons.Activity,
            CalculateNumberOfActivitiesLogged
        );
    }
}