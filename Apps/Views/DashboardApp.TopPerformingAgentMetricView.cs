/*
The agent with the highest total revenue generated from closed deals within the selected date range.
SELECT Agent.FirstName, Agent.LastName, SUM(Deal.Amount) AS TotalRevenue FROM Deal JOIN Agent ON Deal.AgentId = Agent.Id WHERE Deal.DealStatus.Name = 'Closed' AND Deal.CloseDate BETWEEN StartDate AND EndDate GROUP BY Agent.Id ORDER BY TotalRevenue DESC LIMIT 1
*/
namespace Test21.Apps.Views;

public class TopPerformingAgentMetricView(DateTime fromDate, DateTime toDate) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();

        async Task<MetricRecord> CalculateTopPerformingAgent()
        {
            await using var db = factory.CreateDbContext();

            var currentPeriodTopAgent = await db.Deals
                .Where(d => d.DealStatus.Name == "Closed" && d.CloseDate >= fromDate && d.CloseDate <= toDate)
                .GroupBy(d => new { d.AgentId, d.Agent.FirstName, d.Agent.LastName })
                .Select(g => new
                {
                    AgentId = g.Key.AgentId,
                    FirstName = g.Key.FirstName,
                    LastName = g.Key.LastName,
                    TotalRevenue = g.Sum(d => (double)(d.Amount ?? 0))
                })
                .OrderByDescending(g => g.TotalRevenue)
                .FirstOrDefaultAsync();

            var periodLength = toDate - fromDate;
            var previousFromDate = fromDate.AddDays(-periodLength.TotalDays);
            var previousToDate = fromDate.AddDays(-1);

            var previousPeriodTopAgent = await db.Deals
                .Where(d => d.DealStatus.Name == "Closed" && d.CloseDate >= previousFromDate && d.CloseDate <= previousToDate)
                .GroupBy(d => new { d.AgentId, d.Agent.FirstName, d.Agent.LastName })
                .Select(g => new
                {
                    AgentId = g.Key.AgentId,
                    FirstName = g.Key.FirstName,
                    LastName = g.Key.LastName,
                    TotalRevenue = g.Sum(d => (double)(d.Amount ?? 0))
                })
                .OrderByDescending(g => g.TotalRevenue)
                .FirstOrDefaultAsync();

            if (currentPeriodTopAgent == null)
            {
                return new MetricRecord(
                    MetricFormatted: "N/A",
                    TrendComparedToPreviousPeriod: null,
                    GoalAchieved: null,
                    GoalFormatted: null
                );
            }

            double? trend = null;
            if (previousPeriodTopAgent != null && previousPeriodTopAgent.TotalRevenue > 0)
            {
                trend = (currentPeriodTopAgent.TotalRevenue - previousPeriodTopAgent.TotalRevenue) / previousPeriodTopAgent.TotalRevenue;
            }

            var goal = previousPeriodTopAgent?.TotalRevenue * 1.1;
            double? goalAchievement = goal > 0 ? (double?)(currentPeriodTopAgent.TotalRevenue / goal ): null;

            return new MetricRecord(
                MetricFormatted: $"{currentPeriodTopAgent.FirstName} {currentPeriodTopAgent.LastName} - {currentPeriodTopAgent.TotalRevenue.ToString("C0")}",
                TrendComparedToPreviousPeriod: trend,
                GoalAchieved: goalAchievement,
                GoalFormatted: goal?.ToString("C0")
            );
        }

        return new MetricView(
            "Top Performing Agent",
            Icons.Award,
            CalculateTopPerformingAgent
        );
    }
}